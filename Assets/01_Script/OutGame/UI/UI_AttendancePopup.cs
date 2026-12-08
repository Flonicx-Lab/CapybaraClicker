using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업의 칸과 안내를 갱신하고 수령과 닫기 입력을 처리한다.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ClaimableMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "내일 다시 받을 수 있습니다.";

    [SerializeField] private UI_AttendanceSlot[] _slots; // 1일차부터 순서대로
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private GameObject _confetti;

    [Header("재화 아이콘")]
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;

    private readonly ClaimAttendanceUseCase _claimAttendanceUseCase = new();

    private void Awake()
    {
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    private void OnEnable()
    {
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        _confetti.SetActive(false);
        ShowRewards();
        Refresh();
    }

    private void OnDisable()
    {
        // 종료 시 AttendanceManager가 먼저 파괴됐을 수 있다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnDestroy()
    {
        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
        }
    }

    private void OnClaimButtonClicked()
    {
        if (_claimAttendanceUseCase.Execute())
        {
            _confetti.SetActive(true);
        }
    }

    private void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
    }

    private void ShowRewards()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            Currency reward = AttendanceManager.Instance.GetReward(i);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
            _slots[i].SetReward(i + 1, reward, icon);
        }
    }

    private void Refresh()
    {
        bool canClaim = _claimAttendanceUseCase.CanExecute();
        int checkedCount = AttendanceManager.Instance.CheckedCount;

        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetState(i < checkedCount, canClaim && i == checkedCount);
        }

        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? ClaimableMessage : ClaimedMessage;

        // 켜 둔 채 날짜가 바뀌면 어제의 축하 효과를 치운다.
        if (canClaim)
        {
            _confetti.SetActive(false);
        }
    }
}
