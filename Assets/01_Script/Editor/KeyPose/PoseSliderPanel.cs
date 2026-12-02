using System;
using UnityEditor;
using UnityEngine;

// 편집 중인 키 자세의 팔, 손가락, 몸통 조절 막대를 그리고 복사본에 적용한다.
// 편집 창이 직렬화해 들고 있으므로 접힘 상태와 손 모양이 재컴파일 뒤에도 남는다.
[Serializable]
public sealed class PoseSliderPanel
{
    // 근육값 슬라이더 범위. 원본의 손목 근육은 기준 보정 뒤 대략 -1.2~0.7 안에 있어 그보다 조금 넓게 둔다.
    private const float MuscleSliderLimit = 1.5f;
    private const float ElbowSliderLimit = 180f; // 도
    private const float PullBackLimit = 30f; // cm
    private const float PullForwardLimit = 20f; // cm
    private const string ElbowMuscle = "Forearm Stretch";

    // 관절마다 묶은 근육 슬라이더. 이름의 앞 단어가 슬라이더 왼쪽(−), 뒷 단어가 오른쪽(+)이다. Unity 근육 이름의 순서를 따른다.
    // 사람형 아바타에는 손을 길이 방향으로 돌리는 근육이 없어, 회전 기즈모로 그 방향을 돌리면 저장할 때 팔 비틀림으로 나뉘고 범위 밖은 잘린다.
    // 그래서 비틀림과 손목은 기즈모 대신 이 슬라이더로 조절한다.
    private static readonly (string Joint, string Label, string Muscle)[] s_armSliders =
    {
        ("어깨", "어깨 아래 ↔ 위", "Shoulder Down-Up"),
        ("어깨", "어깨 앞 ↔ 뒤", "Shoulder Front-Back"),
        ("위팔", "팔 아래 ↔ 위", "Arm Down-Up"),
        ("위팔", "팔 앞 ↔ 뒤", "Arm Front-Back"),
        ("위팔", "위팔 비틀림 안 ↔ 밖", "Arm Twist In-Out"),
        ("팔꿈치", "팔꿈치 굽힘 ↔ 폄", ElbowMuscle),
        ("손목", "손바닥 돌림 안 ↔ 밖", "Forearm Twist In-Out"),
        ("손목", "손목 아래 ↔ 위", "Hand Down-Up"),
        ("손목", "손목 안 ↔ 밖", "Hand In-Out"),
    };

    private static readonly (string Label, string Muscle)[] s_bodySliders =
    {
        ("허리 앞 ↔ 뒤", "Spine Front-Back"),
        ("허리 왼 ↔ 오른 기울임", "Spine Left-Right"),
        ("허리 왼 ↔ 오른 비틀기", "Spine Twist Left-Right"),
        ("가슴 앞 ↔ 뒤", "Chest Front-Back"),
        ("가슴 왼 ↔ 오른 기울임", "Chest Left-Right"),
        ("가슴 왼 ↔ 오른 비틀기", "Chest Twist Left-Right"),
        ("윗가슴 앞 ↔ 뒤", "UpperChest Front-Back"),
        ("윗가슴 왼 ↔ 오른 비틀기", "UpperChest Twist Left-Right"),
    };

    [SerializeField] private HandShape[] _handShapes = { HandShape.Grip, HandShape.Grip };
    [SerializeField] private float[] _handCurls = { 1f, 1f };
    // 편집을 시작한 키 자세의 손 위치(애니메이터 기준 좌표). 팔 뒤로 빼기 슬라이더의 0이다.
    [SerializeField] private Vector3[] _handBaselines = new Vector3[2];
    [SerializeField] private bool[] _armFoldouts = { true, true };
    [SerializeField] private bool _isBodyFoldoutOpen;

    // 팔 뒤로 빼기의 0을 지금 복사본의 손 위치로 정한다. 키 편집을 시작할 때 부른다.
    public void SetHandBaselines(Animator copy)
    {
        foreach (HandSide side in new[] { HandSide.Left, HandSide.Right })
        {
            Transform hand = copy.GetBoneTransform(side == HandSide.Left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            _handBaselines[(int)side] = copy.transform.InverseTransformPoint(hand.position);
        }
    }

    public void Draw(Animator copy, KeyPoseTarget target)
    {
        DrawArm(copy, target, HandSide.Left);
        DrawArm(copy, target, HandSide.Right);
        DrawBody(copy);
    }

    // 팔 하나를 어깨 → 위팔 → 팔꿈치 → 손목 → 손가락 순서로 관절마다 조절한다.
    private void DrawArm(Animator copy, KeyPoseTarget target, HandSide side)
    {
        int sideIndex = (int)side;
        string title = side == HandSide.Left ? "왼팔" : "오른팔";
        _armFoldouts[sideIndex] = EditorGUILayout.Foldout(_armFoldouts[sideIndex], title, true, EditorStyles.foldoutHeader);
        if (!_armFoldouts[sideIndex])
        {
            return;
        }

        string prefix = side == HandSide.Left ? "Left " : "Right ";
        float[] muscles = HumanPoseClipUtility.ReadMuscles(copy);
        string joint = string.Empty;
        foreach ((string sliderJoint, string label, string muscle) in s_armSliders)
        {
            if (sliderJoint != joint)
            {
                joint = sliderJoint;
                EditorGUILayout.LabelField(joint, EditorStyles.miniBoldLabel);
            }

            DrawMuscleSlider(copy, muscles, label, prefix + muscle);
            if (muscle == ElbowMuscle)
            {
                DrawElbowSliders(copy, side);
            }
        }

        EditorGUILayout.LabelField("손가락", EditorStyles.miniBoldLabel);
        DrawHand(copy, target, side);
        EditorGUILayout.Space();
    }

    private void DrawBody(Animator copy)
    {
        _isBodyFoldoutOpen = EditorGUILayout.Foldout(_isBodyFoldoutOpen, "몸통", true, EditorStyles.foldoutHeader);
        if (!_isBodyFoldoutOpen)
        {
            return;
        }

        float[] muscles = HumanPoseClipUtility.ReadMuscles(copy);
        foreach ((string label, string muscle) in s_bodySliders)
        {
            DrawMuscleSlider(copy, muscles, label, muscle);
        }
    }

    private static void DrawMuscleSlider(Animator copy, float[] muscles, string label, string muscleName)
    {
        int index = Array.IndexOf(HumanTrait.MuscleName, muscleName);
        EditorGUI.BeginChangeCheck();
        float value = EditorGUILayout.Slider(
            new GUIContent("  " + label, muscleName), muscles[index], -MuscleSliderLimit, MuscleSliderLimit);
        if (EditorGUI.EndChangeCheck())
        {
            PoseEditSession.SetMuscle(copy, index, value, label);
            SceneView.RepaintAll();
        }
    }

    // 손가락은 마디를 하나씩 돌리지 않고 모양 버튼과 감기 막대 하나로 정한다.
    private void DrawHand(Animator copy, KeyPoseTarget target, HandSide side)
    {
        int handIndex = (int)side;
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Space(EditorGUIUtility.labelWidth * 0.1f);
            foreach (HandShape shape in new[] { HandShape.Open, HandShape.Grip, HandShape.Pinch })
            {
                DrawHandShapeButton(copy, side, shape);
            }

            if (GUILayout.Button("기준 자세"))
            {
                MuscleGroup group = side == HandSide.Left ? MuscleGroup.LeftFingers : MuscleGroup.RightFingers;
                PoseEditSession.ApplyFingersFromClip(copy, side, target.FindReference(group), 0f, "기준 손가락 적용");
            }
        }

        EditorGUI.BeginChangeCheck();
        _handCurls[handIndex] = EditorGUILayout.Slider("  감기", _handCurls[handIndex], 0f, HandPoseLibrary.MaxCurl);
        if (EditorGUI.EndChangeCheck())
        {
            PoseEditSession.ApplyHandShape(copy, side, _handShapes[handIndex], _handCurls[handIndex], "감기 조절");
        }
    }

    private void DrawHandShapeButton(Animator copy, HandSide side, HandShape shape)
    {
        int handIndex = (int)side;
        string label = shape switch
        {
            HandShape.Open => "편 손",
            HandShape.Grip => "쥔 손",
            _ => "집는 손",
        };
        if (!GUILayout.Button(label))
        {
            return;
        }

        _handShapes[handIndex] = shape;
        if (shape == HandShape.Grip)
        {
            _handCurls[handIndex] = 1f;
        }

        PoseEditSession.ApplyHandShape(copy, side, shape, _handCurls[handIndex], $"{label} 적용");
    }

    // 팔 뒤로 빼기는 손째 뒤로 옮기며 팔꿈치가 따라 굽고, 팔꿈치 돌림은 손을 둔 채 팔꿈치만 어깨-손 축 둘레로 돌린다.
    // 손이 고정되면 팔꿈치는 원 위만 돌 수 있어, 자세에 따라 돌림을 키워도 뒤가 아니라 위로 갈 수 있다.
    private void DrawElbowSliders(Animator copy, HandSide side)
    {
        Vector3 baseline = _handBaselines[(int)side];
        EditorGUI.BeginChangeCheck();
        float centimeters = EditorGUILayout.Slider(
            new GUIContent("  팔 앞 ↔ 뒤로 빼기 (cm)", "손째 몸 뒤쪽으로 옮기고 팔꿈치가 따라 굽는다. 0은 편집을 시작한 자세"),
            ArmPoseLibrary.FindPullBack(copy, side, baseline) * 100f,
            -PullForwardLimit,
            PullBackLimit);
        if (EditorGUI.EndChangeCheck())
        {
            PoseEditSession.SetPullBack(copy, side, baseline, centimeters / 100f, "팔 뒤로 빼기");
            SceneView.RepaintAll();
        }

        EditorGUI.BeginChangeCheck();
        float degrees = EditorGUILayout.Slider(
            new GUIContent("  팔꿈치 돌림 (도, 손 고정)", "손은 그 자리에 두고 팔꿈치만 돌린다. 0도는 팔꿈치가 아래"),
            ArmPoseLibrary.FindElbowSwivel(copy, side),
            -ElbowSliderLimit,
            ElbowSliderLimit);
        if (EditorGUI.EndChangeCheck())
        {
            PoseEditSession.SetElbowSwivel(copy, side, degrees, "팔꿈치 돌림");
            SceneView.RepaintAll();
        }
    }
}
