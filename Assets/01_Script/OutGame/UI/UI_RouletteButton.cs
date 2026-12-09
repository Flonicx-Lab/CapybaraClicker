using UnityEngine;
using UnityEngine.UI;

// 룰렛 버튼을 누르면 룰렛창을 열고, 남은 횟수가 있으면 빨간 점을 켠다.
[RequireComponent(typeof(Button))]
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private UI_RoulettePopup _popup;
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
        RouletteManager.Instance.OnRouletteChanged += RefreshRedDot;
        RefreshRedDot();
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= RefreshRedDot;
        }
    }

    private void RefreshRedDot()
    {
        _redDot.SetActive(RouletteManager.Instance.GetRemaining() > 0);
    }

    private void OnButtonClicked()
    {
        _popup.gameObject.SetActive(true);
    }
}
