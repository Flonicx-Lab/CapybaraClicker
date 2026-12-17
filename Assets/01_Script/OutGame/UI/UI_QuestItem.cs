using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 한 줄의 이름, 진행도, 보상과 진행 상태를 표시하고 수령 입력을 전달한다.
public class UI_QuestItem : MonoBehaviour
{
    private const string InProgressLabel = "진행 중";
    private const string ClaimableLabel = "받기";
    private const string CompletedLabel = "완료";

    [Header("줄")]
    [SerializeField] private QuestType _questType;

    [Header("화면 요소")]
    [SerializeField] private Image _background;
    [SerializeField] private Image _iconFrame;
    [SerializeField] private Image _rewardIcon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private Image _progressBackground;
    [SerializeField] private Image _progressFill;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;

    [Header("행 배경")]
    [SerializeField] private Sprite _inProgressBackground;
    [SerializeField] private Sprite _claimableBackground;
    [SerializeField] private Sprite _completedBackground;

    [Header("진행 바")]
    [SerializeField] private Sprite _partialFill;
    [SerializeField] private Sprite _fullFill;
    [SerializeField] private Sprite _completedFill;
    [SerializeField] private Sprite _progressBackgroundSprite;
    [SerializeField] private Sprite _completedProgressBackground;

    [Header("아이콘 테두리와 버튼")]
    [SerializeField] private Sprite _iconFrameSprite;
    [SerializeField] private Sprite _completedIconFrame;
    [SerializeField] private Sprite _inProgressButton;
    [SerializeField] private Sprite _completedButton;

    [Header("보상 아이콘")]
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private ClaimQuestUseCase _claimQuestUseCase;

    private enum RowState
    {
        InProgress,
        Claimable,
        Completed
    }

    private void Awake()
    {
        _claimQuestUseCase = new ClaimQuestUseCase();
    }

    private void OnEnable()
    {
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        QuestManager.Instance.OnQuestChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= Refresh;
        }
    }

    private void OnClaimButtonClicked()
    {
        _claimQuestUseCase.ExecuteAsync(_questType).Forget();
    }

    private void Refresh()
    {
        IReadOnlyQuest quest = QuestManager.Instance.Get(_questType);
        QuestStepSpec step = quest.CurrentStep;
        Currency reward = step.Reward;

        _nameText.text = string.Format(quest.Spec.NameFormat, step.Target.ToFormattedString());
        _progressBar.value = (float)(quest.DisplayProgress / step.Target);
        _progressText.text = $"{quest.DisplayProgress.ToFormattedString()} / {step.Target.ToFormattedString()}";
        _rewardIcon.sprite = reward.Type == CurrencyType.Gem ? _gemIcon : _goldIcon;
        _rewardText.text = $"+{reward}";
        ApplyState(CalculateState(quest));
    }

    private void ApplyState(RowState state)
    {
        bool isCompleted = state == RowState.Completed;
        _progressBackground.sprite = isCompleted ? _completedProgressBackground : _progressBackgroundSprite;
        _iconFrame.sprite = isCompleted ? _completedIconFrame : _iconFrameSprite;

        // 버튼은 SpriteSwap이라 비활성일 때 비활성 스프라이트가 보인다. 완료 줄만 완료 모양으로 바꾼다.
        SpriteState spriteState = _claimButton.spriteState;
        spriteState.disabledSprite = isCompleted ? _completedButton : _inProgressButton;
        _claimButton.spriteState = spriteState;
        _claimButton.interactable = state == RowState.Claimable && PlayerDataManager.Instance.IsAvailable;

        switch (state)
        {
            case RowState.Claimable:
                _background.sprite = _claimableBackground;
                _progressFill.sprite = _fullFill;
                _claimLabel.text = ClaimableLabel;
                break;
            case RowState.Completed:
                _background.sprite = _completedBackground;
                _progressFill.sprite = _completedFill;
                _claimLabel.text = CompletedLabel;
                break;
            default:
                _background.sprite = _inProgressBackground;
                _progressFill.sprite = _partialFill;
                _claimLabel.text = InProgressLabel;
                break;
        }
    }

    private static RowState CalculateState(IReadOnlyQuest quest)
    {
        if (quest.IsCompleted)
        {
            return RowState.Completed;
        }

        return QuestManager.Instance.CanClaim(quest.Type) ? RowState.Claimable : RowState.InProgress;
    }
}
