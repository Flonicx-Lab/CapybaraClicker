using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 검증 항목 하나를 실행한다: 씬을 열고 Play를 시작한 뒤 사전 준비를 부른다.
// Play 시작의 도메인 리로드를 넘기기 위해 실행 중인 항목 id를 SessionState에 둔다.
[InitializeOnLoad]
public static class VerificationRunner
{
    private const string PendingKey = "Verification.Pending";
    // 씬 시작 처리(각 객체의 Start 등)가 끝나기를 기다리는 시간.
    private const double SettleSeconds = 0.5;

    // 단계 안에서 yield한 하위 단계를 먼저 끝내도록 쌓는다.
    private static readonly Stack<IEnumerator> s_steps = new();
    private static double s_applyTime;
    private static double s_nextStepTime;

    // 해제하지 않는다. 스크립트가 다시 컴파일되면 도메인이 통째로 교체되어 구독도 함께 사라진다.
    static VerificationRunner()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    public static void Run(VerificationItem item)
    {
        SessionState.SetString(PendingKey, item.id);
        if (EditorApplication.isPlaying)
        {
            // 끝나면 EnteredEditMode에서 이어서 시작한다.
            EditorApplication.isPlaying = false;
            return;
        }

        StartPlay(item);
    }

    private static void StartPlay(VerificationItem item)
    {
        if (!string.IsNullOrEmpty(item.scene))
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                SessionState.EraseString(PendingKey);
                return;
            }

            EditorSceneManager.OpenScene(item.scene, OpenSceneMode.Single);
        }

        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange change)
    {
        VerificationItem item = FindPending();
        if (item == null)
        {
            return;
        }

        if (change == PlayModeStateChange.EnteredEditMode)
        {
            StartPlay(item);
        }
        else if (change == PlayModeStateChange.EnteredPlayMode)
        {
            s_applyTime = EditorApplication.timeSinceStartup + SettleSeconds;
            EditorApplication.update += ApplyWhenReady;
        }
    }

    private static VerificationItem FindPending()
    {
        string id = SessionState.GetString(PendingKey, string.Empty);
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        return VerificationChecklist.LoadItems().Find(item => item.id == id);
    }

    private static void ApplyWhenReady()
    {
        if (!EditorApplication.isPlaying)
        {
            EditorApplication.update -= ApplyWhenReady;
            return;
        }

        if (EditorApplication.timeSinceStartup < s_applyTime)
        {
            return;
        }

        EditorApplication.update -= ApplyWhenReady;
        VerificationItem item = FindPending();
        SessionState.EraseString(PendingKey);
        if (item == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(item.setup))
        {
            RunSetup(item.setup);
        }

        Debug.Log($"[검증] {item.title}\n{item.check}");
    }

    private static void RunSetup(string name)
    {
        MethodInfo method = TypeCache.GetMethodsWithAttribute<VerifySetupAttribute>()
            .FirstOrDefault(candidate => candidate.GetCustomAttribute<VerifySetupAttribute>().Name == name);
        if (method == null)
        {
            Debug.LogError($"[검증] 사전 준비 '{name}'을 찾지 못했습니다. [VerifySetup(\"{name}\")]을 붙인 static 함수를 확인하세요.");
            return;
        }

        object returned = method.Invoke(null, null);
        if (returned is string)
        {
            Debug.Log($"[검증] {name}: {returned}");
            return;
        }

        if (returned is IEnumerator)
        {
            s_steps.Clear();
            s_steps.Push((IEnumerator)returned);
            s_nextStepTime = 0d;
            EditorApplication.update += TickSteps;
        }
    }

    // 여러 단계 사전 준비를 실제 시간으로 진행한다. yield float는 그만큼 기다리고, yield string은 콘솔에 남긴다.
    private static void TickSteps()
    {
        if (!EditorApplication.isPlaying)
        {
            EditorApplication.update -= TickSteps;
            return;
        }

        if (EditorApplication.timeSinceStartup < s_nextStepTime)
        {
            return;
        }

        IEnumerator current = s_steps.Peek();
        if (!current.MoveNext())
        {
            s_steps.Pop();
            if (s_steps.Count == 0)
            {
                EditorApplication.update -= TickSteps;
            }

            return;
        }

        ApplyStepValue(current.Current);
    }

    private static void ApplyStepValue(object stepValue)
    {
        if (stepValue is IEnumerator)
        {
            s_steps.Push((IEnumerator)stepValue);
        }
        else if (stepValue is float)
        {
            s_nextStepTime = EditorApplication.timeSinceStartup + (float)stepValue;
        }
        else if (stepValue is string)
        {
            Debug.Log($"[검증] {stepValue}");
        }
    }
}
