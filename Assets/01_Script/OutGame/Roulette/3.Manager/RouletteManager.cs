using System;
using UnityEngine;

// 서버 표의 룰렛 보상과 확정된 하루 사용 횟수를 알려 주고 변경을 알린다.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private Roulette _roulette;
    private RequestQueue _queue;
    private DayChangeDetector _dayChangeDetector;

    public event Action OnRouletteChanged;

    public RouletteRewardTableSO RewardTable => PlayerDataManager.Instance.Tables.Roulette;
    public bool CanSpin => !_queue.IsCommandPending && GetRemaining() > 0;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 로그인 가드는 다른 매니저가 LoginScene으로 돌려보내므로 여기서는 저장소만 만들지 않는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            return;
        }

        _queue = PlayerDataManager.Instance.Queue;
        _roulette = PlayerDataManager.Instance.Data.GetRoulette();
        _dayChangeDetector = new DayChangeDetector(PlayerDataManager.Instance.Today);
        PlayerDataManager.Instance.OnAvailabilityChanged += OnAvailabilityChanged;
        PlayerDataManager.Instance.OnPlayerDataChanged += OnPlayerDataChanged;
        _queue.OnQueueChanged += OnAvailabilityChanged;
    }

    private void Update()
    {
        if (_dayChangeDetector == null)
        {
            return;
        }

        if (_dayChangeDetector.TryDetectChange(PlayerDataManager.Instance.Today))
        {
            OnRouletteChanged?.Invoke();
        }
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnAvailabilityChanged -= OnAvailabilityChanged;
            PlayerDataManager.Instance.OnPlayerDataChanged -= OnPlayerDataChanged;
        }

        if (_queue != null)
        {
            _queue.OnQueueChanged -= OnAvailabilityChanged;
        }
    }

    public int GetRemaining()
    {
        if (!PlayerDataManager.Instance.IsAvailable)
        {
            return 0;
        }

        return _roulette.GetRemaining(PlayerDataManager.Instance.Today);
    }

    private void OnPlayerDataChanged()
    {
        _roulette = PlayerDataManager.Instance.Data.GetRoulette();
        OnRouletteChanged?.Invoke();
    }

    private void OnAvailabilityChanged()
    {
        OnRouletteChanged?.Invoke();
    }
}
