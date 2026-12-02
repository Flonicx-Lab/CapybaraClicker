using System;
using UnityEngine;

// 키포즈 편집기로 고칠 동작 하나의 설정. 새 동작은 이 자료만 만들면 같은 편집기로 고칠 수 있다.
[CreateAssetMenu(menuName = "Animation/Key Pose Target", fileName = "KeyPoseTarget")]
public sealed class KeyPoseTarget : ScriptableObject
{
    [Serializable]
    public struct ChannelRule
    {
        public MuscleGroup Group;
        public ChannelMode Mode;
    }

    public enum HandStartSource
    {
        // 기준 자세의 손가락을 쓴다. 물건을 쥔 손처럼 기준 자세가 이미 정상인 손.
        Reference,

        // HandPoseLibrary 모양으로 만든다.
        Shape,
    }

    [Serializable]
    public struct HandStart
    {
        public HandStartSource Source;
        public HandShape Shape;
        [Range(0f, HandPoseLibrary.MaxCurl)] public float Curl;

        [Tooltip("이 손 손가락의 기준 자세. 비우면 기준 자세 클립을 쓴다. 손가락만 따로 레이어로 받는 손(왼손 파지 등)에 넣는다")]
        public AnimationClip Reference;
    }

    // 키 시각에 붙이는 동작 설명. 편집자는 전체 애니메이션이 아니라 키 자세만 보므로 그 자세가 무슨 동작인지 적어 둔다.
    [Serializable]
    public struct KeyNote
    {
        public float Time;
        public string Label;
    }

    private const float SameTimeTolerance = 0.0005f; // 초

    [Header("원본")]
    [Tooltip("원본 클립 대신 결과 클립을 재생할 덮어쓰기 컨트롤러")]
    [SerializeField] private AnimatorOverrideController _overrides;
    [SerializeField] private string _layerName = "Base Layer";
    [Tooltip("원본 클립과 상태 속도를 이 상태에서 읽는다")]
    [SerializeField] private string _stateName;
    [Tooltip("게임에서 동작을 재생하는 시간. 0이면 Animator 상태 배속을 따른다")]
    [Min(0f)][SerializeField] private float _gameDuration;

    [Header("자세")]
    [Tooltip("시작·끝 키와 기준 보정 채널의 기준. 이 동작 앞뒤로 이어지는 자세")]
    [SerializeField] private AnimationClip _referencePose;
    [SerializeField] private AnimationClip _keys;
    [Tooltip("구운 결과. 덮어쓰기로 원본 대신 재생된다")]
    [SerializeField] private AnimationClip _result;
    [Tooltip("처음 키를 만들 때 쓰는 사이 키 시각(원본 클립 초)")]
    [SerializeField] private float[] _initialKeyTimes = Array.Empty<float>();
    [Tooltip("첫 키와 마지막 키를 기준 자세로 두어 앞뒤 동작과 튀지 않게 잇는다")]
    [SerializeField] private bool _matchReferenceAtEnds = true;
    [Tooltip("시작·종료 키의 편집과 덮어쓰기를 막는다")]
    [SerializeField] private bool _lockEndpoints;
    [Tooltip("5개 키에서 K0·K4, K1·K3을 같은 자세로 저장하는 왕복 동작. K2는 따로 편집한다")]
    [SerializeField] private bool _repeatReturnPoses;

    [Tooltip("키 사이에 원본의 잔움직임을 남기는 비율. 1이면 원본 리듬을 다 남기고, 0이면 키 사이를 매끄럽게만 잇는다. " +
             "원본을 빠르게 재생하거나 키를 크게 고치면 잔움직임이 손을 크게 돌게 하므로 낮춘다")]
    [Range(0f, 1f)][SerializeField] private float _originalMotion = 1f;

    [Header("채널")]
    [Tooltip("목록에 없는 묶음은 Offset이다")]
    [SerializeField] private ChannelRule[] _rules = Array.Empty<ChannelRule>();
    [SerializeField] private HandStart _leftHand;
    [SerializeField] private HandStart _rightHand;

    [Header("설명")]
    [Tooltip("키 시각(원본 클립 초)마다 붙이는 동작 설명")]
    [SerializeField] private System.Collections.Generic.List<KeyNote> _keyNotes = new();

    public AnimatorOverrideController Overrides => _overrides;
    public string LayerName => _layerName;
    public string StateName => _stateName;
    public float GameDuration => _gameDuration;
    public AnimationClip ReferencePose => _referencePose;
    public AnimationClip Keys => _keys;
    public AnimationClip Result => _result;
    public float[] InitialKeyTimes => _initialKeyTimes;
    public bool MatchReferenceAtEnds => _matchReferenceAtEnds;
    public bool LockEndpoints => _lockEndpoints;
    public bool RepeatReturnPoses => _repeatReturnPoses;
    public float OriginalMotion => _originalMotion;
    public HandStart LeftHand => _leftHand;
    public HandStart RightHand => _rightHand;

    public void SetOriginalMotion(float value)
    {
        _originalMotion = Mathf.Clamp01(value);
    }

    public string FindNote(float time)
    {
        int index = FindNoteIndex(time);
        return index >= 0 ? _keyNotes[index].Label : string.Empty;
    }

    // 빈 설명을 넣으면 그 시각의 설명을 지운다.
    public void SetNote(float time, string label)
    {
        int index = FindNoteIndex(time);
        if (index >= 0)
        {
            _keyNotes.RemoveAt(index);
        }

        if (!string.IsNullOrEmpty(label))
        {
            _keyNotes.Add(new KeyNote { Time = time, Label = label });
        }
    }

    private int FindNoteIndex(float time)
    {
        return _keyNotes.FindIndex(note => Mathf.Abs(note.Time - time) < SameTimeTolerance);
    }

    // 근육 묶음의 기준 자세 클립. 손가락은 손마다 따로 둘 수 있다.
    public AnimationClip FindReference(MuscleGroup group)
    {
        AnimationClip hand = group == MuscleGroup.LeftFingers ? _leftHand.Reference
            : group == MuscleGroup.RightFingers ? _rightHand.Reference
            : null;
        return hand != null ? hand : _referencePose;
    }

    public ChannelMode FindMode(MuscleGroup group)
    {
        foreach (ChannelRule rule in _rules)
        {
            if (rule.Group == group)
            {
                return rule.Mode;
            }
        }

        return ChannelMode.Offset;
    }
}
