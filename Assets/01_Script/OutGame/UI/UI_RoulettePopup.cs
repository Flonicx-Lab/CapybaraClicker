using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛창의 칸 표시, 회전 연출, 돌리기와 닫기 입력을 처리한다.
public class UI_RoulettePopup : MonoBehaviour
{
    private const CurrencyType RewardType = CurrencyType.Gem; // 룰렛은 젬만 준다
    private const float SpinDuration = 3f;
    private const int ExtraTurnCount = 4;
    private const float FullTurnAngle = 360f;
    private const float SlotAngle = 60f;
    private const float FirstSlotCenterAngle = 30f; // 0번 칸 중심이 Pin에서 반시계 쪽으로 떨어진 각도
    private const float StopJitterAngle = 18f; // 칸 경계(30)에 걸쳐 멈추지 않게 칸 중심에서 벗어나는 최대 각도
    private const string ReadyMessage = "룰렛을 돌려 보세요.";
    private const string SpinningMessage = "두근두근!";
    private const string ExhaustedMessage = "내일 다시 돌릴 수 있습니다.";

    [Header("보상 칸")]
    [SerializeField] private TextMeshProUGUI[] _amountTexts; // 0번 칸부터 순서대로

    [Header("회전")]
    [SerializeField] private RectTransform _wheel;

    [Header("화면 요소")]
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private UI_Currency _currencyDisplay;

    private SpinRouletteUseCase _spinRouletteUseCase;
    private bool _isSpinning;
    private float _endAngle;

    private void Awake()
    {
        _spinRouletteUseCase = new SpinRouletteUseCase();
    }

    private void OnEnable()
    {
        RefreshIdleState();
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
    }

    private void Start()
    {
        IReadOnlyList<RouletteRewardSpec> specs = RouletteManager.Instance.RewardTable.Specs;
        for (int i = 0; i < specs.Count; i++)
        {
            _amountTexts[i].text = specs[i].Reward.ToString();
        }
    }

    private void OnDisable()
    {
        _spinButton.onClick.RemoveListener(OnSpinButtonClicked);
        _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }

        if (_isSpinning)
        {
            FinishSpin(); // 닫는 순간을 정지로 본다
        }
    }

    private async void OnSpinButtonClicked()
    {
        if (_isSpinning || !_spinRouletteUseCase.CanExecute())
        {
            return;
        }

        _isSpinning = true;
        _endAngle = _wheel.localEulerAngles.z;
        _spinButton.interactable = false;
        _messageText.text = SpinningMessage;
        // 응답을 받으면 바로 OnCurrencyChanged가 나가므로 요청 전에 멈춘다.
        _currencyDisplay.HoldDisplay(RewardType);
        int slot = await _spinRouletteUseCase.ExecuteAsync();

        // 응답을 기다리는 동안 창이 닫혔으면 OnDisable이 이미 정리했다.
        if (this == null || !_isSpinning)
        {
            return;
        }

        if (slot < 0)
        {
            FinishSpin();
            RefreshIdleState();
            return;
        }

        RefreshRemainingText();
        StartCoroutine(SpinRoutine(slot));
    }

    private void OnRouletteChanged()
    {
        // 회전 중에는 연출을 깨지 않도록 FinishSpin에서 갱신한다.
        if (_isSpinning)
        {
            return;
        }

        RefreshIdleState();
    }

    private void OnCloseButtonClicked()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator SpinRoutine(int slot)
    {
        float startAngle = _wheel.localEulerAngles.z;
        _endAngle = CalculateEndAngle(startAngle, slot);
        float elapsed = 0f;
        while (elapsed < SpinDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / SpinDuration);
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f); // 끝으로 갈수록 느려진다
            _wheel.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(startAngle, _endAngle, easedProgress));
            yield return null;
        }

        Currency reward = RouletteManager.Instance.RewardTable.Specs[slot].Reward;
        _messageText.text = $"{reward}젬을 받았습니다.";
        FinishSpin();
    }

    private void FinishSpin()
    {
        _wheel.localEulerAngles = new Vector3(0f, 0f, _endAngle);
        _isSpinning = false;
        _spinButton.interactable = _spinRouletteUseCase.CanExecute();
        RefreshRemainingText(); // 회전 중에 자정이 지났을 수 있다
        _currencyDisplay.ReleaseDisplay(RewardType);
    }

    private void RefreshIdleState()
    {
        bool canSpin = _spinRouletteUseCase.CanExecute();
        _messageText.text = canSpin ? ReadyMessage : ExhaustedMessage;
        _spinButton.interactable = canSpin;
        RefreshRemainingText();
    }

    private void RefreshRemainingText()
    {
        _remainingText.text = $"남은 횟수: {RouletteManager.Instance.GetRemaining()}/{Roulette.DailyLimit}";
    }

    // 시계 방향으로 여러 바퀴 돈 뒤, 당첨 칸이 Pin 아래에 오는 각도를 돌려준다.
    private static float CalculateEndAngle(float startAngle, int slot)
    {
        float slotAngle = -(FirstSlotCenterAngle + SlotAngle * slot) + Random.Range(-StopJitterAngle, StopJitterAngle);
        float minEndAngle = startAngle - ExtraTurnCount * FullTurnAngle;
        int turnCount = Mathf.CeilToInt((slotAngle - minEndAngle) / FullTurnAngle);
        return slotAngle - turnCount * FullTurnAngle;
    }
}
