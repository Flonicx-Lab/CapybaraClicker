using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트창의 모두 받기와 닫기 입력을 처리하고 다음 초기화까지 남은 시간을 보여 준다.
public class UI_QuestPopup : MonoBehaviour
{
    [SerializeField] private Button _claimAllButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _resetText;

    private ClaimAllQuestsUseCase _claimAllQuestsUseCase;
    private int _shownSeconds = -1;

    private void Awake()
    {
        _claimAllQuestsUseCase = new ClaimAllQuestsUseCase();
    }

    private void OnEnable()
    {
        _claimAllButton.onClick.AddListener(OnClaimAllButtonClicked);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
        QuestManager.Instance.OnQuestChanged += RefreshClaimAllButton;
        RefreshClaimAllButton();
        _shownSeconds = -1;
        RefreshResetText();
    }

    private void Update()
    {
        RefreshResetText();
    }

    private void OnDisable()
    {
        _claimAllButton.onClick.RemoveListener(OnClaimAllButtonClicked);
        _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= RefreshClaimAllButton;
        }
    }

    private void OnClaimAllButtonClicked()
    {
        _claimAllQuestsUseCase.ExecuteAsync().Forget();
    }

    private void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
    }

    private void RefreshClaimAllButton()
    {
        _claimAllButton.interactable = _claimAllQuestsUseCase.CanExecute();
    }

    // 매 프레임 문자열을 만들지 않도록 남은 초가 바뀔 때만 글자를 고친다.
    private void RefreshResetText()
    {
        TimeSpan remaining = QuestDailyReset.CalculateTimeUntilReset(PlayerDataManager.Instance.Now);
        int seconds = (int)remaining.TotalSeconds;
        if (seconds == _shownSeconds)
        {
            return;
        }

        _shownSeconds = seconds;
        _resetText.text = $"초기화까지 {remaining.Hours:00}:{remaining.Minutes:00}:{remaining.Seconds:00}";
    }
}
