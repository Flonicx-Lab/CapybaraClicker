using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// 사람형 근육 클립을 읽고 쓰는 공통 처리. 자세 도구와 키포즈 편집기가 함께 쓴다.
// MCP 검증 명령은 다른 어셈블리라 public으로 둔다. 에디터 어셈블리라 빌드에는 들어가지 않는다.
public static class HumanPoseClipUtility
{
    private static readonly string[] s_fingerNames = { "Thumb", "Index", "Middle", "Ring", "Little" };
    private static HashSet<string> s_musclePropertyNames;
    private static Dictionary<string, string> s_muscleNameByProperty;

    public static float[] ReadMuscles(Animator animator)
    {
        using var handler = new HumanPoseHandler(animator.avatar, animator.transform);
        var pose = new HumanPose();
        handler.GetHumanPose(ref pose);
        return pose.muscles;
    }

    // 클립에 없는 근육은 지금 값을 둔다.
    public static void ApplyMuscles(Animator animator, AnimationClip clip, float time)
    {
        using var handler = new HumanPoseHandler(animator.avatar, animator.transform);
        var pose = new HumanPose();
        handler.GetHumanPose(ref pose);
        for (int i = 0; i < pose.muscles.Length; i++)
        {
            pose.muscles[i] = Evaluate(clip, ToPropertyName(HumanTrait.MuscleName[i]), time, pose.muscles[i]);
        }

        handler.SetHumanPose(ref pose);
    }

    public static void WriteClip(AnimationClip clip, AnimationClip target, bool loop, AnimationClip additiveReference)
    {
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        settings.hasAdditiveReferencePose = additiveReference != null;
        settings.additiveReferencePoseClip = additiveReference;
        settings.additiveReferencePoseTime = 0f;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        clip.name = target.name;
        EditorUtility.CopySerialized(clip, target);
        EditorUtility.SetDirty(target);
    }

    public static AnimationClip LoadOrCreateOverride(AnimatorOverrideController overrides, AnimationClip source, string path)
    {
        AnimationClip current = overrides[source];
        if (current != null && current != source)
        {
            return current;
        }

        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        overrides[source] = clip;
        EditorUtility.SetDirty(overrides);
        return clip;
    }

    public static void SetClampedAuto(AnimationCurve curve)
    {
        for (int i = 0; i < curve.length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
            AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
        }
    }

    public static float Evaluate(AnimationClip clip, string propertyName, float time, float fallback)
    {
        AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, Binding(propertyName));
        return curve == null ? fallback : curve.Evaluate(time);
    }

    public static AnimationCurve GetCurve(AnimationClip clip, string propertyName)
    {
        return AnimationUtility.GetEditorCurve(clip, Binding(propertyName));
    }

    public static void SetCurve(AnimationClip clip, string propertyName, AnimationCurve curve)
    {
        AnimationUtility.SetEditorCurve(clip, Binding(propertyName), curve);
    }

    public static EditorCurveBinding Binding(string propertyName)
    {
        return EditorCurveBinding.FloatCurve(string.Empty, typeof(Animator), propertyName);
    }

    // Root와 IK 목표 커브를 빼고 근육 커브만 고른다.
    public static bool IsMuscle(string propertyName)
    {
        if (s_musclePropertyNames == null)
        {
            s_musclePropertyNames = new HashSet<string>();
            foreach (string muscleName in HumanTrait.MuscleName)
            {
                s_musclePropertyNames.Add(ToPropertyName(muscleName));
            }
        }

        return s_musclePropertyNames.Contains(propertyName);
    }

    // 클립 속성 이름을 HumanTrait 근육 이름으로 되돌린다. 근육이 아니면 null이다.
    public static string MuscleNameOf(string propertyName)
    {
        if (s_muscleNameByProperty == null)
        {
            s_muscleNameByProperty = new Dictionary<string, string>();
            foreach (string muscleName in HumanTrait.MuscleName)
            {
                s_muscleNameByProperty[ToPropertyName(muscleName)] = muscleName;
            }
        }

        return s_muscleNameByProperty.TryGetValue(propertyName, out string name) ? name : null;
    }

    // 손가락 근육 "Right Index 1 Stretched", "Right Index Spread"는 클립에서
    // "RightHand.Index.1 Stretched", "RightHand.Index.Spread"로 저장된다.
    public static string ToPropertyName(string muscleName)
    {
        string[] parts = muscleName.Split(' ');
        if (parts.Length < 3 || System.Array.IndexOf(s_fingerNames, parts[1]) < 0)
        {
            return muscleName;
        }

        string rest = string.Join(" ", parts, 2, parts.Length - 2);
        return char.IsDigit(parts[2][0])
            ? $"{parts[0]}Hand.{parts[1]}.{parts[2]} {string.Join(" ", parts, 3, parts.Length - 3)}"
            : $"{parts[0]}Hand.{parts[1]}.{rest}";
    }

    public static bool IsFingerMuscle(string muscleName)
    {
        string[] parts = muscleName.Split(' ');
        return parts.Length >= 3 && System.Array.IndexOf(s_fingerNames, parts[1]) >= 0;
    }
}
