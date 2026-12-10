using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 한 줄의 이름, 진행도, 보상과 수령 가능 상태를 표시하고 수령 입력을 전달한다.
public class UI_QuestItem : MonoBehaviour
{
    private const string InProgressLabel = "진행 중";
    private const string ClaimableLabel = "받기";

    [Header("줄")]
    [SerializeField] private QuestType _questType;

    [Header("화면 요소")]
    [SerializeField] private Image _background;
    [SerializeField] private Image _rewardIcon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private Image _progressFill;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;

    [Header("상태별 스프라이트")]
    [SerializeField] private Sprite _inProgressBackground;
    [SerializeField] private Sprite _claimableBackground;
    [SerializeField] private Sprite _partialFill;
    [SerializeField] private Sprite _fullFill;

    [Header("보상 아이콘")]
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private ClaimQuestUseCase _claimQuestUseCase;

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
        _claimQuestUseCase.Execute(_questType);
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

        bool canClaim = quest.CanClaim;
        _background.sprite = canClaim ? _claimableBackground : _inProgressBackground;
        _progressFill.sprite = canClaim ? _fullFill : _partialFill;
        _claimButton.interactable = canClaim; // 비활성 스프라이트는 버튼의 SpriteSwap이 진행 중 모양으로 바꾼다
        _claimLabel.text = canClaim ? ClaimableLabel : InProgressLabel;
    }
}
