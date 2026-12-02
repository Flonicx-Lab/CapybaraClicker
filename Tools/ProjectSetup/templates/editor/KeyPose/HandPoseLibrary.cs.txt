using System.Collections.Generic;
using UnityEngine;

// 손가락을 근육값이 아니라 뼈 각도로 굽혀 손 모양을 만든다.
// 아바타에 따라 손가락 근육값이 정상 자세에서도 ±1을 크게 벗어나, 다른 클립 값이나 짐작한 근육값으로는 정상 손이 나오지 않는다.
public static class HandPoseLibrary
{
    public const float MaxCurl = 1.2f;
    // 손바닥 쪽 판정에 쓰는 시험 회전 각도
    private const float ProbeAngle = 5f; // 도
    private const int ThumbFinger = 0;
    private const int IndexFinger = 1;
    private const int LittleFinger = 4;
    private const int ProximalJoint = 0;
    private const int DistalJoint = 2;
    // 쥔 손의 엄지 목표는 검지 끝에서 엄지 쪽으로 떨어뜨려 파지 공간을 남긴다.
    private const float GripThumbIndexGap = 0.035f; // m
    // [모양] 엄지 끝을 맞섬 목표로 돌리는 비율. 편 손은 돌리지 않는다.
    private static readonly float[] s_thumbOpposition = { 0f, 1f, 1f };

    private static readonly HumanBodyBones[][] s_leftFingers =
    {
        new[] { HumanBodyBones.LeftThumbProximal, HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.LeftThumbDistal },
        new[] { HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.LeftIndexDistal },
        new[] { HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftMiddleIntermediate, HumanBodyBones.LeftMiddleDistal },
        new[] { HumanBodyBones.LeftRingProximal, HumanBodyBones.LeftRingIntermediate, HumanBodyBones.LeftRingDistal },
        new[] { HumanBodyBones.LeftLittleProximal, HumanBodyBones.LeftLittleIntermediate, HumanBodyBones.LeftLittleDistal },
    };

    private static readonly HumanBodyBones[][] s_rightFingers =
    {
        new[] { HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal },
        new[] { HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal },
        new[] { HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal },
        new[] { HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal },
        new[] { HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal },
    };

    // [모양][손가락: 엄지, 검지, 중지, 약지, 새끼][마디: 첫·둘째·셋째] 굽힘 각도(도). 캡처로 확인하며 고친다.
    private static readonly float[][][] s_angles =
    {
        new[] // Open
        {
            new[] { 10f, 5f, 5f }, new[] { 8f, 8f, 5f }, new[] { 8f, 8f, 5f }, new[] { 8f, 8f, 5f }, new[] { 8f, 8f, 5f },
        },
        new[] // Grip: 엄지·검지는 여유를 두고 중지부터 새끼손가락까지 차례로 깊게 감싼다.
        {
            new[] { 15f, 12f, 8f }, new[] { 30f, 35f, 15f }, new[] { 45f, 50f, 25f }, new[] { 55f, 60f, 30f }, new[] { 65f, 70f, 35f },
        },
        new[] // Pinch
        {
            new[] { 35f, 30f, 25f }, new[] { 45f, 55f, 35f }, new[] { 30f, 40f, 20f }, new[] { 30f, 40f, 20f }, new[] { 30f, 40f, 20f },
        },
    };

    private static readonly Dictionary<(Avatar, HandSide), Vector3> s_palmByAvatar = new();

    public static List<Transform> FindFingerBones(Animator animator, HandSide side)
    {
        var bones = new List<Transform>();
        foreach (HumanBodyBones[] finger in side == HandSide.Left ? s_leftFingers : s_rightFingers)
        {
            foreach (HumanBodyBones bone in finger)
            {
                Transform transform = animator.GetBoneTransform(bone);
                if (transform != null)
                {
                    bones.Add(transform);
                }
            }
        }

        return bones;
    }

    // 손가락을 아바타 기본 자세(곧은 손가락)로 되돌린 뒤 마디마다 (각도 × curl)만큼 손바닥 쪽으로 굽힌다.
    public static void Apply(Animator animator, HandSide side, HandShape shape, float curl)
    {
        ResetToRest(animator, side);
        Vector3 palm = FindPalmNormal(animator, side);
        HumanBodyBones[][] fingers = side == HandSide.Left ? s_leftFingers : s_rightFingers;
        float[][] angles = s_angles[(int)shape];
        for (int finger = 0; finger < fingers.Length; finger++)
        {
            for (int joint = 0; joint < fingers[finger].Length; joint++)
            {
                Transform bone = animator.GetBoneTransform(fingers[finger][joint]);
                if (bone != null)
                {
                    Flex(bone, palm, angles[finger][joint] * curl);
                }
            }
        }

        // 엄지는 다른 손가락과 굽는 면이 달라 마디를 굽히기만 해서는 손바닥 쪽으로 닫히지 않고 옆으로 벌어진다.
        // 그래서 집는 손은 엄지 끝을 검지 끝으로 돌린다.
        // 쥔 손은 엄지와 검지를 맞붙이지 않고 검지 끝 옆으로 목표를 벌려 여유를 둔다.
        float opposition = s_thumbOpposition[(int)shape];
        if (opposition > 0f)
        {
            Vector3 indexRoot = animator.GetBoneTransform(fingers[IndexFinger][ProximalJoint]).position;
            Vector3 thumbSide = (indexRoot - animator.GetBoneTransform(fingers[LittleFinger][ProximalJoint]).position).normalized;
            Vector3 target = shape == HandShape.Pinch
                ? Tip(animator.GetBoneTransform(fingers[IndexFinger][DistalJoint]))
                : Tip(animator.GetBoneTransform(fingers[IndexFinger][DistalJoint])) + thumbSide * GripThumbIndexGap;
            Transform thumbTip = animator.GetBoneTransform(fingers[ThumbFinger][DistalJoint]);
            float weight = Mathf.Clamp01(curl) * opposition;
            for (int joint = 0; joint < DistalJoint; joint++)
            {
                AimTip(animator.GetBoneTransform(fingers[ThumbFinger][joint]), thumbTip, target, weight);
            }
        }
    }

    // 마디 bone을 돌려 끝 tip이 target 쪽으로 가게 한다. weight만큼만 돈다.
    private static void AimTip(Transform bone, Transform tip, Vector3 target, float weight)
    {
        var toTarget = Quaternion.FromToRotation(Tip(tip) - bone.position, target - bone.position);
        bone.rotation = Quaternion.Slerp(Quaternion.identity, toTarget, weight) * bone.rotation;
    }

    // 세상 기준 손바닥 법선. 캡처 방향을 정할 때도 쓴다.
    public static Vector3 FindPalmNormal(Animator animator, HandSide side)
    {
        Transform hand = animator.GetBoneTransform(side == HandSide.Left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
        return hand.TransformDirection(FindPalmLocal(animator, side));
    }

    private static void ResetToRest(Animator animator, HandSide side)
    {
        var rest = new Dictionary<string, Quaternion>();
        foreach (SkeletonBone skeletonBone in animator.avatar.humanDescription.skeleton)
        {
            rest[skeletonBone.name] = skeletonBone.rotation;
        }

        foreach (Transform bone in FindFingerBones(animator, side))
        {
            if (rest.TryGetValue(bone.name, out Quaternion rotation))
            {
                bone.localRotation = rotation;
            }
        }
    }

    // 손 기준 손바닥 법선. 중지 첫 마디 굽힘 근육을 양 끝으로 넣어 보아 더 많이 움직이는 쪽(굽힘)을 손바닥으로 정한다.
    // 특정 클립에 기대지 않고 아바타만으로 정해지므로 아바타마다 한 번만 잰다.
    private static Vector3 FindPalmLocal(Animator animator, HandSide side)
    {
        if (s_palmByAvatar.TryGetValue((animator.avatar, side), out Vector3 cached))
        {
            return cached;
        }

        Transform[] all = animator.GetComponentsInChildren<Transform>(true);
        var savedRotations = new Quaternion[all.Length];
        var savedPositions = new Vector3[all.Length];
        for (int i = 0; i < all.Length; i++)
        {
            savedRotations[i] = all[i].localRotation;
            savedPositions[i] = all[i].localPosition;
        }

        string prefix = side == HandSide.Left ? "Left" : "Right";
        Transform hand = animator.GetBoneTransform(side == HandSide.Left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
        Transform distal = animator.GetBoneTransform(side == HandSide.Left ? HumanBodyBones.LeftMiddleDistal : HumanBodyBones.RightMiddleDistal);
        int muscle = System.Array.IndexOf(HumanTrait.MuscleName, $"{prefix} Middle 1 Stretched");
        Vector3 straight = hand.InverseTransformPoint(Tip(distal));
        Vector3 bentNegative = hand.InverseTransformPoint(TipWithMuscle(animator, muscle, -1f, distal)) - straight;
        Vector3 bentPositive = hand.InverseTransformPoint(TipWithMuscle(animator, muscle, 1f, distal)) - straight;
        Vector3 bend = bentNegative.sqrMagnitude > bentPositive.sqrMagnitude ? bentNegative : bentPositive;

        for (int i = 0; i < all.Length; i++)
        {
            all[i].localRotation = savedRotations[i];
            all[i].localPosition = savedPositions[i];
        }

        // 굽힘 방향에서 손가락 길이 방향 성분을 빼면 손바닥 법선만 남는다.
        Transform proximal = animator.GetBoneTransform(side == HandSide.Left ? HumanBodyBones.LeftMiddleProximal : HumanBodyBones.RightMiddleProximal);
        Vector3 along = hand.InverseTransformDirection(proximal.position - hand.position).normalized;
        Vector3 palm = Vector3.ProjectOnPlane(bend, along).normalized;
        s_palmByAvatar[(animator.avatar, side)] = palm;
        return palm;
    }

    private static Vector3 TipWithMuscle(Animator animator, int muscleIndex, float value, Transform distal)
    {
        ResetToRest(animator, HandSide.Left);
        ResetToRest(animator, HandSide.Right);
        using var handler = new HumanPoseHandler(animator.avatar, animator.transform);
        var pose = new HumanPose();
        handler.GetHumanPose(ref pose);
        pose.muscles[muscleIndex] = value;
        handler.SetHumanPose(ref pose);
        return Tip(distal);
    }

    // 마디를 손바닥 쪽으로 굽힌다. 축은 마디 방향과 손바닥 법선의 외적이고, 끝이 손바닥 쪽으로 가는 부호를 시험해 고른다.
    private static void Flex(Transform bone, Vector3 palm, float angle)
    {
        Vector3 direction = (Tip(bone) - bone.position).normalized;
        Vector3 axis = Vector3.Cross(direction, palm).normalized;
        Quaternion saved = bone.rotation;
        Vector3 before = Tip(bone);
        bone.rotation = Quaternion.AngleAxis(ProbeAngle, axis) * saved;
        bool isTowardPalm = Vector3.Dot(Tip(bone) - before, palm) > 0f;
        bone.rotation = Quaternion.AngleAxis(isTowardPalm ? angle : -angle, axis) * saved;
    }

    // 끝 마디는 자식 뼈가 없을 수 있어 부모 방향으로 늘여 끝을 잡는다.
    private static Vector3 Tip(Transform bone)
    {
        return bone.childCount > 0
            ? bone.GetChild(0).position
            : bone.position + (bone.position - bone.parent.position) * 0.8f;
    }
}
