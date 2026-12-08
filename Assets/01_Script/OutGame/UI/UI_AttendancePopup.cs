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
    [SerializeField] private GameObject _confetti;

    private void OnEnable()
    {
        // 프리팹이 켜진 예시 상태로 저장되어 있어 열 때마다 끈다.
        _confetti.SetActive(false);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    private void Start()
    {
        for (int i = 0; i < Attendance.CycleLength; i++)
        {
            Currency reward = AttendanceManager.Instance.GetReward(i);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].SetReward(i + 1, reward, icon);
        }
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
    }

    private void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
    }
}
