using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// 검증 목록 창. 항목마다 실행·통과·실패를 누르고, 판정은 results.json에 남는다.
// 창에 다시 들어올 때마다 목록 파일을 읽으므로 AI가 고친 목록이 바로 보인다.
public sealed class VerificationWindow : EditorWindow
{
    private List<VerificationItem> _items = new();
    private List<VerificationResult> _results = new();
    private readonly Dictionary<string, string> _memos = new();
    private Vector2 _scroll;
    private GUIStyle _wrapStyle;

    [MenuItem("Tools/검증 목록")]
    private static void Open()
    {
        GetWindow<VerificationWindow>("검증 목록");
    }

    private void OnEnable()
    {
        Reload();
    }

    private void OnFocus()
    {
        Reload();
    }

    private void Reload()
    {
        _items = VerificationChecklist.LoadItems();
        _results = VerificationChecklist.LoadResults();
    }

    private void OnGUI()
    {
        if (_wrapStyle == null)
        {
            _wrapStyle = new GUIStyle(EditorStyles.label) { wordWrap = true };
        }

        if (_items.Count == 0)
        {
            EditorGUILayout.HelpBox("검증할 항목이 없습니다.\n" + VerificationChecklist.ChecklistPath, MessageType.Info);
            return;
        }

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (VerificationItem item in _items)
        {
            DrawItem(item);
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawItem(VerificationItem item)
    {
        VerificationResult result = _results.Find(existing => existing.id == item.id);
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(item.title, EditorStyles.boldLabel);
                if (result != null)
                {
                    GUILayout.Label(result.verdict == "pass" ? "통과" : "실패", GUILayout.Width(40f));
                }
            }

            EditorGUILayout.LabelField(item.check, _wrapStyle);
            _memos.TryGetValue(item.id, out string memo);
            _memos[item.id] = EditorGUILayout.TextField("실패 메모", memo ?? result?.memo ?? string.Empty);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("실행"))
                {
                    VerificationRunner.Run(item);
                }

                if (GUILayout.Button("통과"))
                {
                    Judge(item, "pass", string.Empty);
                }

                if (GUILayout.Button("실패"))
                {
                    Judge(item, "fail", _memos[item.id]);
                }
            }
        }
    }

    private void Judge(VerificationItem item, string verdict, string memo)
    {
        VerificationChecklist.SaveResult(_results, new VerificationResult
        {
            id = item.id,
            verdict = verdict,
            memo = memo,
            time = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
        });
    }
}
