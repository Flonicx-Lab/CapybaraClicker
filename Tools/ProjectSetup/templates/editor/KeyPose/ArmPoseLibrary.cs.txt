using UnityEngine;

// 손 위치를 고정한 채 팔꿈치 위치를 바꾼다.
// 위팔과 아래팔 길이가 정해져 있어 손이 고정되면 팔꿈치는 어깨-손 축을 도는 원 위에만 있을 수 있다. 그래서 그 축 둘레 각도(돌림)로 조절한다.
public static class ArmPoseLibrary
{
    private const float ProbeAngle = 1f; // 도
    private const float MinReach = 0.001f; // m
    private const float MinAxis = 0.000001f;

    // 기준 손 위치(애니메이터 기준 좌표)에서 몸 뒤쪽으로 손이 옮겨 간 거리(m).
    public static float FindPullBack(Animator animator, HandSide side, Vector3 baselineLocal)
    {
        FindArm(animator, side, out _, out _, out Transform hand);
        return Vector3.Dot(animator.transform.InverseTransformPoint(hand.position) - baselineLocal, Vector3.back);
    }

    // 손을 몸 뒤쪽으로 옮겨 팔을 뺀다. 팔꿈치는 두 뼈 IK로 지금 굽는 쪽을 유지하며 따라오고, 손 방향은 그대로 둔다.
    // 손이 고정되면 팔꿈치는 어깨-손 축 둘레만 돌 수 있어 뒤로 뺄 수 없으므로 손째 옮긴다.
    public static void SetPullBack(Animator animator, HandSide side, Vector3 baselineLocal, float meters)
    {
        FindArm(animator, side, out Transform upper, out Transform lower, out Transform hand);
        float delta = meters - FindPullBack(animator, side, baselineLocal);
        Vector3 target = hand.position + animator.transform.TransformDirection(Vector3.back) * delta;
        Quaternion handRotation = hand.rotation;
        SolveTwoBone(upper, lower, hand, target, lower.position);
        hand.rotation = handRotation;
    }

    // 팔꿈치 각을 목표 거리에 맞추고, 손이 목표를 향하게 위팔을 돌린 뒤, 팔꿈치를 힌트 쪽으로 돌린다.
    public static void SolveTwoBone(Transform upper, Transform lower, Transform hand, Vector3 target, Vector3 hint)
    {
        Vector3 shoulder = upper.position;
        Vector3 elbow = lower.position;
        Vector3 wrist = hand.position;
        float upperLength = Vector3.Distance(shoulder, elbow);
        float lowerLength = Vector3.Distance(elbow, wrist);
        float targetLength = Mathf.Clamp(Vector3.Distance(shoulder, target), MinReach, upperLength + lowerLength - MinReach);

        float currentAngle = Vector3.Angle(shoulder - elbow, wrist - elbow);
        float cosine = (upperLength * upperLength + lowerLength * lowerLength - targetLength * targetLength)
                       / (2f * upperLength * lowerLength);
        float wantedAngle = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f)) * Mathf.Rad2Deg;
        var bendAxis = Vector3.Cross(shoulder - elbow, wrist - elbow);
        if (bendAxis.sqrMagnitude < MinAxis)
        {
            bendAxis = Vector3.Cross(shoulder - elbow, hint - elbow);
        }

        lower.rotation = Quaternion.AngleAxis(wantedAngle - currentAngle, bendAxis.normalized) * lower.rotation;
        upper.rotation = Quaternion.FromToRotation(hand.position - shoulder, target - shoulder) * upper.rotation;

        Vector3 reach = (target - shoulder).normalized;
        var elbowOnPlane = Vector3.ProjectOnPlane(lower.position - shoulder, reach);
        var hintOnPlane = Vector3.ProjectOnPlane(hint - shoulder, reach);
        if (elbowOnPlane.sqrMagnitude > MinAxis && hintOnPlane.sqrMagnitude > MinAxis)
        {
            upper.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(elbowOnPlane, hintOnPlane, reach), reach) * upper.rotation;
        }
    }

    // 0도는 팔꿈치가 몸 아래를 향할 때다. 아래에서 몸 뒤쪽으로 도는 방향이 양수지만, 원을 따라 돌므로 뒤를 지나면 위로 간다.
    public static float FindElbowSwivel(Animator animator, HandSide side)
    {
        FindArm(animator, side, out Transform upper, out Transform lower, out Transform hand);
        Vector3 axis = (hand.position - upper.position).normalized;
        var elbow = Vector3.ProjectOnPlane(lower.position - upper.position, axis);
        return Vector3.SignedAngle(FindReference(axis), elbow, axis) * FindBackSign(animator, axis);
    }

    public static void SetElbowSwivel(Animator animator, HandSide side, float degrees)
    {
        FindArm(animator, side, out Transform upper, out _, out Transform hand);
        Vector3 axis = (hand.position - upper.position).normalized;
        Quaternion handRotation = hand.rotation;
        Quaternion upperRotation = upper.rotation;
        // 회전 방향은 1도를 시험 회전해 잰 값으로 정한다. 각도 부호 규칙을 짐작하지 않는다.
        float current = FindElbowSwivel(animator, side);
        upper.rotation = Quaternion.AngleAxis(ProbeAngle, axis) * upperRotation;
        float direction = Mathf.DeltaAngle(current, FindElbowSwivel(animator, side)) >= 0f ? 1f : -1f;
        // 손은 축 위에 있어 위치는 그대로이고, 회전만 위팔을 따라 돌므로 되돌려 손 방향을 지킨다.
        upper.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, degrees) * direction, axis) * upperRotation;
        hand.rotation = handRotation;
    }

    private static void FindArm(Animator animator, HandSide side, out Transform upper, out Transform lower, out Transform hand)
    {
        bool isLeft = side == HandSide.Left;
        upper = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
        lower = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
        hand = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
    }

    // 축이 거의 수직이면 아래 방향을 쓸 수 없으므로 몸 뒤쪽을 기준으로 쓴다.
    private static Vector3 FindReference(Vector3 axis)
    {
        var reference = Vector3.ProjectOnPlane(Vector3.down, axis);
        return reference.sqrMagnitude > 0.01f ? reference.normalized : Vector3.ProjectOnPlane(Vector3.back, axis).normalized;
    }

    // 몸 뒤쪽이 각도의 양수 쪽이 되도록 부호를 정한다. 왼팔과 오른팔에서 같은 뜻이 된다.
    private static float FindBackSign(Animator animator, Vector3 axis)
    {
        var back = Vector3.ProjectOnPlane(-animator.transform.forward, axis);
        return Vector3.SignedAngle(FindReference(axis), back, axis) >= 0f ? 1f : -1f;
    }
}
