using UnityEngine;
using UnityEngine.UI;

// 퀘스트 버튼을 누르면 퀘스트창을 열고, 받을 단계가 있으면 빨간 점을 켠다.
[RequireComponent(typeof(Button))]
public class UI_QuestButton : MonoBehaviour
{
    [SerializeField] private UI_QuestPopup _popup;
    [SerializeField] private GameObject _redDot;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void Start()
    {
        QuestManager.Instance.OnQuestChanged += RefreshRedDot;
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
