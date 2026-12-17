using UnityEngine;
using UnityEngine.UI;

// 출석창의 7칸 보상 표시와 닫기 입력을 처리한다.
public class UI_AttendancePopup : MonoBehaviour
{
    [Header("보상 칸")]
    [SerializeField] private UI_AttendanceSlot[] _slots; // 1일차부터 순서대로
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    [Header("화면 요소")]
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private GameObject _confetti;

    private AttendanceManager _attendance;
    private readonly ClaimAttendanceUseCase _claimAttendance = new();

    private void OnEnable()
    {
        // 프리팹이 켜진 예시 상태로 저장되어 있어 열 때마다 끈다.
        _confetti.SetActive(false);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _claimButton.interactable = false;
        if (_attendance != null && _attendance.IsLoaded)
        {
            OnAttendanceChanged();
        }
    }

    private void Start()
    {
        _attendance = AttendanceManager.Instance;
        _attendance.OnAttendanceChanged += OnAttendanceChanged;
        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.gameObject.SetActive(false);
        }

        if (_attendance.IsLoaded)
        {
            OnAttendanceChanged();
        }
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
        _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
    }

    private void OnDestroy()
    {
        if (_attendance != null)
        {
            _attendance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    private void OnAttendanceChanged()
    {
        for (int i = 0; i < Attendance.CycleLength; i++)
        {
            Currency reward = _attendance.GetReward(i);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].SetReward(i + 1, reward, icon);
            _slots[i].SetClaimed(_attendance.IsClaimed(i));
            _slots[i].gameObject.SetActive(true);
        }

        _claimButton.interactable = _claimAttendance.CanExecute();
    }

    private async void OnClaimButtonClicked()
    {
        if (await _claimAttendance.ExecuteAsync())
        {
            _confetti.SetActive(true);
        }
    }

    private void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
    }
}
