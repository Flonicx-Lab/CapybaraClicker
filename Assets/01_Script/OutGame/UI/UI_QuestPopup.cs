using UnityEngine;
using UnityEngine.UI;

// 퀘스트창의 모두 받기와 닫기 입력을 처리한다.
public class UI_QuestPopup : MonoBehaviour
{
    [SerializeField] private Button _claimAllButton;
    [SerializeField] private Button _closeButton;

    private ClaimAllQuestsUseCase _claimAllQuestsUseCase;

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
        _claimAllQuestsUseCase.Execute();
    }

    private void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
    }

    private void RefreshClaimAllButton()
    {
        _claimAllButton.interactable = _claimAllQuestsUseCase.CanExecute();
    }
}
