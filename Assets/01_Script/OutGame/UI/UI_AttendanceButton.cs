using UnityEngine;
using UnityEngine.UI;

// 받을 출석 보상이 있으면 레드닷을 켜고, 버튼을 누르면 출석 팝업을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        _button.onClick.AddListener(OnButtonClicked);
        Refresh();
    }

    private void OnDestroy()
    {
        // 종료 시 AttendanceManager가 먼저 파괴됐을 수 있다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }

        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }

    private void OnButtonClicked()
    {
        _popup.gameObject.SetActive(true);
    }

    private void Refresh()
    {
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}
