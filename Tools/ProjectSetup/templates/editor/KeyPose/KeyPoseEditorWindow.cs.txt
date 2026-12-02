using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// KeyPoseTarget 하나를 골라 키 자세를 편집하고 굽는 공통 창.
// 모든 조작은 Ctrl+Z로 되돌릴 수 있고, 재컴파일 뒤에도 복사본과 편집 상태가 남는다.
internal sealed class KeyPoseEditorWindow : EditorWindow
{
    private const string MenuPath = "Tools/Animation/Key Pose Editor";
    private const string CopyName = "KeyPoseEditor";
    private const float ButtonWidth = 60f;

    [SerializeField] private KeyPoseTarget _target;
    [SerializeField] private int _editingIndex = -1;
    [SerializeField] private float _previewTime;
    [SerializeField] private float _newKeyTime;
    [SerializeField] private bool _isWarningListOpen;
    [SerializeField] private PoseSliderPanel _sliders = new();
    [SerializeField] private Vector2 _scroll;

    [System.NonSerialized] private List<(string Muscle, float Peak)> _outOfRange;
    [System.NonSerialized] private KeyPoseTarget _warningTarget;

    [MenuItem(MenuPath)]
    private static void Open()
    {
        KeyPoseEditorWindow window = GetWindow<KeyPoseEditorWindow>("Key Pose");
        var selectedTarget = Selection.activeObject as KeyPoseTarget;
        if (selectedTarget != null)
        {
            window.SelectTarget(selectedTarget);
        }
    }

    [MenuItem(MenuPath, true)]
    private static bool CanOpen()
    {
        return !EditorApplication.isPlaying;
    }

    private void OnEnable()
    {
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    // 재컴파일 때도 불리므로 복사본은 여기서 지우지 않는다.
    private void OnDisable()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
    }

    private void OnDestroy()
    {
        PoseEditSession.DestroyCopy(CopyName);
    }

    private void SelectTarget(KeyPoseTarget target)
    {
        if (_editingIndex >= 0)
        {
            if (_target != target)
            {
                Debug.LogWarning("현재 편집 중인 키를 저장하거나 편집 끝을 누른 뒤 대상을 바꾸세요.", target);
                return;
            }

            ShowEditingModel();
            return;
        }

        _target = target;
        _previewTime = 0f;
        // 복사본은 만들 때의 씬 캐릭터를 본뜬다. 그 뒤 캐릭터에 생긴 변경이 보이도록 대상을 열 때마다 새로 만든다.
        PoseEditSession.DestroyCopy(CopyName);
        if (KeyPoseBaker.HasKeys(target))
        {
            float[] times = KeyPoseBaker.FindKeyTimes(target);
            int index = target.RepeatReturnPoses || times.Length <= 2 ? 0 : 1;
            EditKey(index, times[index]);
        }

        Repaint();
    }

    private void OnUndoRedo()
    {
        Animator copy = PoseEditSession.FindCopy(CopyName);
        if (copy != null && _editingIndex < 0 && _target != null)
        {
            HumanPoseClipUtility.ApplyMuscles(copy, _target.Result, _previewTime * FindSpeed());
        }

        Repaint();
        SceneView.RepaintAll();
    }

    private void OnGUI()
    {
        if (EditorApplication.isPlaying)
        {
            EditorGUILayout.HelpBox("Play 중에는 편집할 수 없습니다.", MessageType.Info);
            return;
        }

        _target = (KeyPoseTarget)EditorGUILayout.ObjectField("대상", _target, typeof(KeyPoseTarget), false);
        if (_target == null)
        {
            return;
        }

        if (_target.RepeatReturnPoses)
        {
            EditorGUILayout.HelpBox("왕복 동작: K0 → K1 → K2 → K3 → K4. 저장하면 K0 ↔ K4, K1 ↔ K3이 함께 갱신됩니다.", MessageType.Info);
        }

        if (GUILayout.Button("모델·기즈모 보기"))
        {
            SelectTarget(_target);
        }

        KeyPoseBaker.Source source = KeyPoseBaker.FindSource(_target);
        if (source.Clip == null)
        {
            EditorGUILayout.HelpBox($"{_target.LayerName} 레이어에 {_target.StateName} 상태가 없습니다.", MessageType.Error);
            return;
        }

        float speed = FindSpeed();
        float gameLength = source.Clip.length / speed;
        EditorGUILayout.LabelField($"원본 {source.Clip.name} {source.Clip.length:F2}초, 미리보기 배속 {speed:F2} → 게임 {gameLength:F2}초");
        DrawWarnings(source.Clip);
        DrawOriginalMotion();
        if (!KeyPoseBaker.HasKeys(_target))
        {
            if (GUILayout.Button("키 만들기"))
            {
                CreateKeys();
            }

            return;
        }

        using var scroll = new EditorGUILayout.ScrollViewScope(_scroll);
        _scroll = scroll.scrollPosition;
        DrawKeys(speed, gameLength);
        Animator copy = PoseEditSession.FindCopy(CopyName);
        if (_editingIndex >= 0 && copy != null)
        {
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("손 위치는 회전 기즈모로, 나머지는 아래 관절별 조절로 맞춥니다. 모든 조절은 Ctrl+Z로 되돌립니다.", MessageType.None);
            _sliders.Draw(copy, _target);
        }

        EditorGUILayout.Space();
        DrawPreview(copy, speed, gameLength);
    }

    private void DrawWarnings(AnimationClip source)
    {
        if (_outOfRange == null || _warningTarget != _target)
        {
            _outOfRange = KeyPoseBaker.FindOutOfRange(source);
            _warningTarget = _target;
        }

        if (_outOfRange.Count == 0)
        {
            return;
        }

        string title = $"원본 근육값이 범위(±1)를 벗어난 채널 {_outOfRange.Count}개 (아바타와 기준이 어긋남)";
        _isWarningListOpen = EditorGUILayout.Foldout(_isWarningListOpen, title, true);
        if (!_isWarningListOpen)
        {
            return;
        }

        foreach ((string muscle, float peak) in _outOfRange)
        {
            EditorGUILayout.LabelField($"  {muscle}", $"{peak:F2}");
        }
    }

    // 키 사이 움직임에 원본 잔움직임을 얼마나 남길지. 손을 놓으면 다시 굽는다.
    private void DrawOriginalMotion()
    {
        EditorGUI.BeginChangeCheck();
        float originalMotion = EditorGUILayout.Slider(
            new GUIContent("원본 움직임 섞기", "1: 키 사이에 원본 리듬을 다 남김. 0: 키 사이를 매끄럽게만 이음. 손이 키 사이에서 크게 돌면 낮춘다"),
            _target.OriginalMotion,
            0f,
            1f);
        if (EditorGUI.EndChangeCheck())
        {
            RecordClips("원본 움직임 섞기");
            _target.SetOriginalMotion(originalMotion);
            EditorUtility.SetDirty(_target);
            KeyPoseBaker.Bake(_target);
        }
    }

    private void DrawKeys(float speed, float gameLength)
    {
        float[] times = KeyPoseBaker.FindKeyTimes(_target);
        for (int i = 0; i < times.Length; i++)
        {
            DrawKey(i, times[i], speed, i == 0 || i == times.Length - 1);
        }

        using (new EditorGUI.DisabledScope(_target.RepeatReturnPoses))
        using (new EditorGUILayout.HorizontalScope())
        {
            _newKeyTime = EditorGUILayout.Slider("새 키 게임 초", _newKeyTime, 0f, gameLength);
            if (GUILayout.Button("추가", GUILayout.Width(ButtonWidth)))
            {
                RecordClips("키 추가");
                KeyPoseBaker.AddKey(_target, _newKeyTime * speed);
                KeyPoseBaker.Bake(_target);
            }
        }
    }

    private void DrawKey(int index, float time, float speed, bool isFixed)
    {
        bool isPoseLocked = isFixed && _target.LockEndpoints;
        using (new EditorGUILayout.HorizontalScope())
        {
            GUIStyle style = index == _editingIndex ? EditorStyles.boldLabel : EditorStyles.label;
            EditorGUILayout.LabelField($"K{index}  게임 {time / speed:F2}초 (원본 {time:F2}초)", style);
            using (new EditorGUI.DisabledScope(isPoseLocked))
            {
                if (GUILayout.Button("편집", GUILayout.Width(ButtonWidth)))
                {
                    EditKey(index, time);
                }
            }

            using (new EditorGUI.DisabledScope(index != _editingIndex || isPoseLocked))
            {
                if (GUILayout.Button("저장", GUILayout.Width(ButtonWidth)))
                {
                    RecordClips("키 저장");
                    float[] muscles = HumanPoseClipUtility.ReadMuscles(PoseEditSession.FindCopy(CopyName));
                    KeyPoseBaker.WriteKey(_target, time, muscles);
                    KeyPoseBaker.Bake(_target);
                }
            }

            // 처음과 끝은 앞뒤 동작과 이어야 하므로 지우지 못한다.
            using (new EditorGUI.DisabledScope(isFixed || _target.RepeatReturnPoses))
            {
                if (GUILayout.Button("삭제", GUILayout.Width(ButtonWidth)))
                {
                    RecordClips("키 삭제");
                    KeyPoseBaker.DeleteKey(_target, time);
                    _target.SetNote(time, string.Empty);
                    KeyPoseBaker.Bake(_target);
                    _editingIndex = -1;
                }
            }
        }

        // 편집자는 키 자세만 보므로 그 자세가 무슨 동작인지 키 바로 아래에 둔다. 여기서 바로 고칠 수 있다.
        EditorGUI.BeginChangeCheck();
        string note = EditorGUILayout.DelayedTextField("  동작", _target.FindNote(time));
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(_target, "동작 설명");
            _target.SetNote(time, note);
            EditorUtility.SetDirty(_target);
        }
    }

    // 미리보기 시각이 어느 두 키 사이인지와 그 두 키의 동작을 알려 준다.
    private string DescribeSegment(float sourceTime)
    {
        float[] times = KeyPoseBaker.FindKeyTimes(_target);
        for (int i = 0; i < times.Length - 1; i++)
        {
            if (sourceTime <= times[i + 1])
            {
                return $"K{i} {_target.FindNote(times[i])}  →  K{i + 1} {_target.FindNote(times[i + 1])}";
            }
        }

        return string.Empty;
    }

    // 편집 중에는 사령관이 잡은 자세를 덮어쓰지 않도록 막대를 잠근다.
    private void DrawPreview(Animator copy, float speed, float gameLength)
    {
        if (copy == null)
        {
            if (GUILayout.Button("미리보기 복사본 만들기"))
            {
                copy = CreateCopy();
                if (copy != null)
                {
                    HumanPoseClipUtility.ApplyMuscles(copy, _target.Result, _previewTime * speed);
                }
            }

            return;
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUI.DisabledScope(_editingIndex >= 0))
            {
                EditorGUI.BeginChangeCheck();
                _previewTime = EditorGUILayout.Slider("미리보기 게임 초", _previewTime, 0f, gameLength);
                if (EditorGUI.EndChangeCheck())
                {
                    HumanPoseClipUtility.ApplyMuscles(copy, _target.Result, _previewTime * speed);
                    SceneView.RepaintAll();
                }
            }

            using (new EditorGUI.DisabledScope(_editingIndex < 0))
            {
                if (GUILayout.Button("편집 끝", GUILayout.Width(ButtonWidth)))
                {
                    _editingIndex = -1;
                    HumanPoseClipUtility.ApplyMuscles(copy, _target.Result, _previewTime * speed);
                }
            }
        }

        if (_editingIndex < 0)
        {
            EditorGUILayout.LabelField("  지금", DescribeSegment(_previewTime * speed), EditorStyles.wordWrappedLabel);
        }
    }

    private void EditKey(int index, float time)
    {
        Animator copy = PoseEditSession.FindCopy(CopyName);
        if (copy == null)
        {
            copy = CreateCopy();
        }

        if (copy == null)
        {
            return;
        }

        PoseEditSession.ApplyClip(copy, _target.Keys, time, $"K{index} 편집");
        _editingIndex = index;
        _sliders.SetHandBaselines(copy);
        Selection.activeTransform = copy.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        ShowEditingModel();
    }

    // 대상의 덮어쓰기 컨트롤러나 그 원본 컨트롤러를 쓰는 씬 캐릭터를 복사한다.
    private Animator CreateCopy()
    {
        RuntimeAnimatorController baseController = _target.Overrides.runtimeAnimatorController;
        foreach (Animator animator in FindObjectsByType<Animator>(FindObjectsSortMode.None))
        {
            RuntimeAnimatorController controller = animator.runtimeAnimatorController;
            bool usesTarget = controller == _target.Overrides || controller == baseController;
            if (usesTarget && animator.isHuman && animator.gameObject.name != CopyName)
            {
                return PoseEditSession.CreateCopy(CopyName, animator);
            }
        }

        Debug.LogError(
            $"{_target.name}: 덮어쓰기 컨트롤러나 그 원본 컨트롤러를 쓰는 Humanoid Animator가 열린 씬에 없습니다. 캐릭터를 씬에 두고 다시 여세요.",
            _target);
        return null;
    }

    private static void ShowEditingModel()
    {
        Animator copy = PoseEditSession.FindCopy(CopyName);
        if (copy == null)
        {
            return;
        }

        var bounds = new Bounds(copy.transform.position + Vector3.up * 0.9f, Vector3.one * 0.1f);
        foreach (Renderer renderer in copy.GetComponentsInChildren<Renderer>())
        {
            renderer.forceRenderingOff = false;
            var skin = renderer as SkinnedMeshRenderer;
            if (skin != null)
            {
                skin.updateWhenOffscreen = true;
            }

            bounds.Encapsulate(renderer.bounds);
        }

        SceneView view = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView : GetWindow<SceneView>();
        view.Show();
        view.drawGizmos = true;
        Tools.hidden = false;
        Tools.current = Tool.Rotate;
        Tools.pivotRotation = PivotRotation.Local;
        view.Frame(bounds, true);
        view.Focus();
        SceneView.RepaintAll();
    }

    private void CreateKeys()
    {
        Animator copy = PoseEditSession.FindCopy(CopyName);
        if (copy == null)
        {
            copy = CreateCopy();
        }

        if (copy == null)
        {
            return;
        }

        RecordClips("키 만들기");
        KeyPoseBaker.CreateKeys(_target, copy);
        KeyPoseBaker.Bake(_target);
        HumanPoseClipUtility.ApplyMuscles(copy, _target.Result, _previewTime * FindSpeed());
    }

    // 키와 결과를 함께 기록해 Ctrl+Z 한 번에 둘 다 되돌린다.
    private void RecordClips(string undoName)
    {
        Undo.RegisterCompleteObjectUndo(new Object[] { _target, _target.Keys, _target.Result, _target.Overrides }, undoName);
    }

    private float FindSpeed()
    {
        if (_target.GameDuration > 0f)
        {
            return KeyPoseBaker.FindSource(_target).Clip.length / _target.GameDuration;
        }

        float speed = KeyPoseBaker.FindSource(_target).StateSpeed;
        return speed > 0f ? speed : 1f;
    }
}
