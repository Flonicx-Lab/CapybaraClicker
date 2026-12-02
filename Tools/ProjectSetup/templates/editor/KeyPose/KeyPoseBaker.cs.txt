using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// 키 묶음 만들기, 키 쓰기, 굽기를 맡는다. 되돌리기 기록은 부르는 쪽(편집 창)이 한다.
// 결과는 근육 묶음의 채널 규칙에 따라 정한다.
//   Offset:   R(t) = O(t) + D(t),  D = ClampedAuto(키 시각마다 K − O)
//   Baseline: O'(t) = O(t) + (Ref(0) − O(0)),  R(t) = O'(t) + D'(t)
//   Replace:  R(t) = ClampedAuto(K)
public static class KeyPoseBaker
{
    private const float SameTimeTolerance = 0.0005f; // 초
    private const float MuscleRange = 1f;

    public readonly struct Source
    {
        public Source(AnimationClip clip, float stateSpeed)
        {
            Clip = clip;
            StateSpeed = stateSpeed;
        }

        public AnimationClip Clip { get; }
        public float StateSpeed { get; }
    }

    // 원본 클립과 상태 속도는 컨트롤러의 상태에서 읽는다. 상태가 없으면 Clip이 null이다.
    public static Source FindSource(KeyPoseTarget target)
    {
        var controller = (AnimatorController)target.Overrides.runtimeAnimatorController;
        foreach (AnimatorControllerLayer layer in controller.layers)
        {
            if (layer.name != target.LayerName)
            {
                continue;
            }

            foreach (ChildAnimatorState child in layer.stateMachine.states)
            {
                if (child.state.name == target.StateName)
                {
                    return new Source((AnimationClip)child.state.motion, child.state.speed);
                }
            }
        }

        return default;
    }

    public static bool HasKeys(KeyPoseTarget target)
    {
        return AnimationUtility.GetCurveBindings(target.Keys).Length > 0;
    }

    public static float[] FindKeyTimes(KeyPoseTarget target)
    {
        AnimationCurve curve = HumanPoseClipUtility.GetCurve(target.Keys, HumanPoseClipUtility.ToPropertyName(HumanTrait.MuscleName[0]));
        var times = new List<float>();
        if (curve != null)
        {
            foreach (Keyframe key in curve.keys)
            {
                times.Add(key.time);
            }
        }

        return times.ToArray();
    }

    // 키 묶음을 처음부터 만든다. 손 모양 키는 복사본 손을 굽혀 근육값을 읽으므로 복사본이 필요하다.
    public static void CreateKeys(KeyPoseTarget target, Animator copy)
    {
        AnimationClip source = FindSource(target).Clip;
        var times = new List<float> { 0f };
        times.AddRange(target.InitialKeyTimes);
        times.Add(source.length);
        float[] leftShape = ReadHandStart(target, copy, HandSide.Left);
        float[] rightShape = ReadHandStart(target, copy, HandSide.Right);

        target.Keys.ClearCurves();
        for (int i = 0; i < HumanTrait.MuscleName.Length; i++)
        {
            string muscleName = HumanTrait.MuscleName[i];
            string propertyName = HumanPoseClipUtility.ToPropertyName(muscleName);
            MuscleGroup group = MuscleGroups.Classify(muscleName);
            ChannelMode mode = target.FindMode(group);
            AnimationCurve original = HumanPoseClipUtility.GetCurve(source, propertyName);
            float reference = HumanPoseClipUtility.Evaluate(target.FindReference(group), propertyName, 0f, Value(original, 0f));
            float baseline = reference - Value(original, 0f);
            float[] shape = group == MuscleGroup.LeftFingers ? leftShape : group == MuscleGroup.RightFingers ? rightShape : null;

            var curve = new AnimationCurve();
            for (int k = 0; k < times.Count; k++)
            {
                float time = times[k];
                bool isEnd = k == 0 || k == times.Count - 1;
                float value = target.RepeatReturnPoses || isEnd && target.MatchReferenceAtEnds ? reference
                    : mode == ChannelMode.Baseline ? Value(original, time) + baseline
                    : mode == ChannelMode.Replace && shape != null ? shape[i]
                    : Value(original, time);
                curve.AddKey(time, value);
            }

            HumanPoseClipUtility.SetClampedAuto(curve);
            HumanPoseClipUtility.SetCurve(target.Keys, propertyName, curve);
        }

        EditorUtility.SetDirty(target.Keys);
    }

    // 시각 time의 키를 근육값 배열로 덮어쓴다. 그 시각에 키가 없으면 새로 넣는다.
    public static void WriteKey(KeyPoseTarget target, float time, float[] muscles)
    {
        if (IsLockedEndpoint(target, time))
        {
            return;
        }
        bool isReferenceKey = time <= SameTimeTolerance
            || target.RepeatReturnPoses && time >= target.Keys.length - SameTimeTolerance;
        bool updateReference = target.RepeatReturnPoses && isReferenceKey && target.ReferencePose != null;
        if (updateReference)
        {
            Undo.RecordObject(target.ReferencePose, "K0 복귀 기준 갱신");
        }
        float[] times = target.RepeatReturnPoses ? FindKeyTimes(target) : System.Array.Empty<float>();
        int savedIndex = System.Array.FindIndex(times, keyTime => Mathf.Abs(keyTime - time) < SameTimeTolerance);
        int pairedIndex = times.Length == 5 && savedIndex >= 0 ? times.Length - 1 - savedIndex : -1;
        for (int i = 0; i < muscles.Length; i++)
        {
            string propertyName = HumanPoseClipUtility.ToPropertyName(HumanTrait.MuscleName[i]);
            AnimationCurve curve = HumanPoseClipUtility.GetCurve(target.Keys, propertyName) ?? new AnimationCurve();
            int index = FindKeyIndex(curve, time);
            if (index >= 0)
            {
                curve.MoveKey(index, new Keyframe(time, muscles[i]));
            }
            else
            {
                curve.AddKey(time, muscles[i]);
            }

            // 왕복 동작은 어느 쪽 키를 고쳐도 같은 자세인 복귀 키를 함께 갱신한다.
            if (pairedIndex >= 0 && pairedIndex != savedIndex)
            {
                int pairedKey = FindKeyIndex(curve, times[pairedIndex]);
                if (pairedKey >= 0)
                {
                    curve.MoveKey(pairedKey, new Keyframe(times[pairedIndex], muscles[i]));
                }
            }

            HumanPoseClipUtility.SetClampedAuto(curve);
            HumanPoseClipUtility.SetCurve(target.Keys, propertyName, curve);
            if (updateReference)
            {
                float end = Mathf.Max(target.ReferencePose.length, 1f / target.ReferencePose.frameRate);
                HumanPoseClipUtility.SetCurve(target.ReferencePose, propertyName,
                    new AnimationCurve(new Keyframe(0f, muscles[i]), new Keyframe(end, muscles[i])));
            }
        }

        EditorUtility.SetDirty(target.Keys);
        if (updateReference)
        {
            EditorUtility.SetDirty(target.ReferencePose);
        }
    }

    // 새 키는 그 시각의 구운 결과 자세로 넣어 결과가 바뀌지 않게 한다.
    public static void AddKey(KeyPoseTarget target, float time)
    {
        float[] muscles = new float[HumanTrait.MuscleName.Length];
        for (int i = 0; i < muscles.Length; i++)
        {
            string propertyName = HumanPoseClipUtility.ToPropertyName(HumanTrait.MuscleName[i]);
            muscles[i] = HumanPoseClipUtility.Evaluate(target.Result, propertyName, time, 0f);
        }

        WriteKey(target, time, muscles);
    }

    public static void DeleteKey(KeyPoseTarget target, float time)
    {
        if (IsLockedEndpoint(target, time))
        {
            return;
        }
        foreach (string muscleName in HumanTrait.MuscleName)
        {
            string propertyName = HumanPoseClipUtility.ToPropertyName(muscleName);
            AnimationCurve curve = HumanPoseClipUtility.GetCurve(target.Keys, propertyName);
            int index = curve == null ? -1 : FindKeyIndex(curve, time);
            if (index < 0)
            {
                continue;
            }

            curve.RemoveKey(index);
            HumanPoseClipUtility.SetClampedAuto(curve);
            HumanPoseClipUtility.SetCurve(target.Keys, propertyName, curve);
        }

        EditorUtility.SetDirty(target.Keys);
    }

    private static bool IsLockedEndpoint(KeyPoseTarget target, float time)
    {
        return target.LockEndpoints && (time <= SameTimeTolerance
            || time >= target.Keys.length - SameTimeTolerance);
    }

    public static void Bake(KeyPoseTarget target)
    {
        AnimationClip source = FindSource(target).Clip;
        var result = new AnimationClip { frameRate = source.frameRate };
        int frameCount = Mathf.RoundToInt(source.length * source.frameRate);
        foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(source))
        {
            AnimationCurve original = AnimationUtility.GetEditorCurve(source, binding);
            string muscleName = HumanPoseClipUtility.MuscleNameOf(binding.propertyName);
            AnimationCurve keys = muscleName == null ? null : AnimationUtility.GetEditorCurve(target.Keys, binding);
            AnimationCurve curve = keys == null
                ? original
                : BakeChannel(target, source, original, keys, binding.propertyName, MuscleGroups.Classify(muscleName), frameCount);
            AnimationUtility.SetEditorCurve(result, binding, curve);
        }

        // 원본에 없는 근육은 덧댈 원본이 없으므로 키 곡선 그대로 쓴다.
        foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(target.Keys))
        {
            if (AnimationUtility.GetEditorCurve(source, binding) == null)
            {
                AnimationUtility.SetEditorCurve(result, binding, AnimationUtility.GetEditorCurve(target.Keys, binding));
            }
        }

        AnimationClipSettings previousSettings = AnimationUtility.GetAnimationClipSettings(target.Result);
        HumanPoseClipUtility.WriteClip(result, target.Result, false,
            previousSettings.hasAdditiveReferencePose ? previousSettings.additiveReferencePoseClip : null);
        if (previousSettings.hasAdditiveReferencePose)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(target.Result);
            settings.additiveReferencePoseTime = previousSettings.additiveReferencePoseTime;
            AnimationUtility.SetAnimationClipSettings(target.Result, settings);
        }
        target.Overrides[source] = target.Result;
        EditorUtility.SetDirty(target.Overrides);
        AssetDatabase.SaveAssets();
    }

    // 원본에서 근육값이 ±1을 넘는 채널. 아바타와 원본의 기준이 어긋났다는 신호다.
    public static List<(string Muscle, float Peak)> FindOutOfRange(AnimationClip source)
    {
        var found = new List<(string, float)>();
        foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(source))
        {
            string muscleName = HumanPoseClipUtility.MuscleNameOf(binding.propertyName);
            if (muscleName == null)
            {
                continue;
            }

            float peak = 0f;
            foreach (Keyframe key in AnimationUtility.GetEditorCurve(source, binding).keys)
            {
                peak = Mathf.Abs(key.value) > Mathf.Abs(peak) ? key.value : peak;
            }

            if (Mathf.Abs(peak) > MuscleRange)
            {
                found.Add((muscleName, peak));
            }
        }

        return found;
    }

    private static AnimationCurve BakeChannel(
        KeyPoseTarget target,
        AnimationClip source,
        AnimationCurve original,
        AnimationCurve keys,
        string propertyName,
        MuscleGroup group,
        int frameCount)
    {
        ChannelMode mode = target.FindMode(group);
        float baseline = mode == ChannelMode.Baseline
            ? HumanPoseClipUtility.Evaluate(target.FindReference(group), propertyName, 0f, original.Evaluate(0f)) - original.Evaluate(0f)
            : 0f;
        // 결과 = 키를 잇는 매끄러운 곡선 S + 원본 잔움직임 × w. 잔움직임은 원본에서 원본을 키 시각에만 이은 곡선을 뺀 것이다.
        // w = 1이면 원본 리듬을 다 남기고, 0이면 키 사이를 매끄럽게만 잇는다. 키 시각에서는 w와 상관없이 결과 = 키다.
        var originalAtKeys = new AnimationCurve();
        foreach (Keyframe key in keys.keys)
        {
            originalAtKeys.AddKey(key.time, original.Evaluate(key.time) + baseline);
        }

        HumanPoseClipUtility.SetClampedAuto(originalAtKeys);
        float originalMotion = target.OriginalMotion;
        // 키 시각이 프레임 사이에 있어도 결과가 키 자세와 같도록 키 시각에도 표본을 둔다.
        var curve = new AnimationCurve();
        for (int i = 0; i <= frameCount; i++)
        {
            float time = source.length * i / frameCount;
            float residual = original.Evaluate(time) + baseline - originalAtKeys.Evaluate(time);
            float value = mode == ChannelMode.Replace
                ? keys.Evaluate(time)
                : keys.Evaluate(time) + residual * originalMotion;
            curve.AddKey(time, value);
        }

        foreach (Keyframe key in keys.keys)
        {
            if (FindKeyIndex(curve, key.time) < 0)
            {
                curve.AddKey(key.time, key.value);
            }
        }

        HumanPoseClipUtility.SetClampedAuto(curve);
        return curve;
    }

    private static float[] ReadHandStart(KeyPoseTarget target, Animator copy, HandSide side)
    {
        KeyPoseTarget.HandStart start = side == HandSide.Left ? target.LeftHand : target.RightHand;
        if (start.Source == KeyPoseTarget.HandStartSource.Reference)
        {
            return ReadReference(target.FindReference(side == HandSide.Left ? MuscleGroup.LeftFingers : MuscleGroup.RightFingers));
        }

        HandPoseLibrary.Apply(copy, side, start.Shape, start.Curl);
        return HumanPoseClipUtility.ReadMuscles(copy);
    }

    private static float[] ReadReference(AnimationClip reference)
    {
        float[] muscles = new float[HumanTrait.MuscleName.Length];
        for (int i = 0; i < muscles.Length; i++)
        {
            muscles[i] = HumanPoseClipUtility.Evaluate(reference, HumanPoseClipUtility.ToPropertyName(HumanTrait.MuscleName[i]), 0f, 0f);
        }

        return muscles;
    }

    private static float Value(AnimationCurve curve, float time)
    {
        return curve == null ? 0f : curve.Evaluate(time);
    }

    private static int FindKeyIndex(AnimationCurve curve, float time)
    {
        for (int i = 0; i < curve.length; i++)
        {
            if (Mathf.Abs(curve[i].time - time) < SameTimeTolerance)
            {
                return i;
            }
        }

        return -1;
    }
}
