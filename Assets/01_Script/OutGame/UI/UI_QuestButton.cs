using UnityEngine;
using UnityEngine.UI;

// 퀘스트 버튼을 누르면 퀘스트창을 열고, 받을 단계가 있으면 빨간 점을 켜며, 날짜가 지나면 하루 초기화를 실행한다.
[RequireComponent(typeof(Button))]
public class UI_QuestButton : MonoBehaviour
{
    [SerializeField] private UI_QuestPopup _popup;
    [SerializeField] private GameObject _redDot;

    private Button _button;
    private ResetDailyQuestsUseCase _resetDailyQuestsUseCase;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _resetDailyQuestsUseCase = new ResetDailyQuestsUseCase();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    // 퀘스트창은 꺼져 있을 수 있어서, 화면에 늘 있는 이 버튼이 꺼진 동안 지난 날짜도 시작할 때 처리한다.
    private void Start()
    {
        QuestManager.Instance.OnQuestChanged += RefreshRedDot;
        QuestManager.Instance.OnDayOver += OnDayOver;
        OnDayOver();
        RefreshRedDot();
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= RefreshRedDot;
            QuestManager.Instance.OnDayOver -= OnDayOver;
        }
    }

    private void OnDayOver()
    {
        if (_resetDailyQuestsUseCase.CanExecute())
        {
            _resetDailyQuestsUseCase.Execute();
        }
    }

    private void RefreshRedDot()
    {
        _redDot.SetActive(QuestManager.Instance.HasClaimable);
    }

    private void OnButtonClicked()
    {
        _popup.gameObject.SetActive(true);
    }
}
