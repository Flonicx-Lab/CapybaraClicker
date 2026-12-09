using System;
using UnityEngine;

// 룰렛 보상 표를 검사하고 보관하며, 하루 사용 횟수를 저장하고 변경을 알린다.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteRewardTableSO _rewardTable;

    private Roulette _roulette;
    private IRouletteRepository _repository;
    private DayChangeDetector _dayChangeDetector;

    public event Action OnRouletteChanged;

    public RouletteRewardTableSO RewardTable => _rewardTable;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        if (_rewardTable == null)
        {
            throw new InvalidOperationException("보상 표가 연결되지 않았습니다. 인스펙터에서 RouletteRewardTableSO를 연결하세요.");
        }

        _rewardTable.Validate();

        // 로그인 가드는 다른 매니저가 LoginScene으로 돌려보내므로 여기서는 저장소만 만들지 않는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            return;
        }

        _repository = new PlayerPrefsRouletteRepository(AccountManager.Instance.Email);
        _roulette = _repository.Load();
        _dayChangeDetector = new DayChangeDetector(DateTime.Today);
    }

    private void Update()
    {
        if (_dayChangeDetector == null)
        {
            return;
        }

        if (_dayChangeDetector.TryDetectChange(DateTime.Today))
        {
            OnRouletteChanged?.Invoke();
        }
    }

    public int GetRemaining()
    {
        return _roulette.GetRemaining(DateTime.Today);
    }

    public bool TryUse()
    {
        if (!_roulette.TryUse(DateTime.Today))
        {
            return false;
        }

        _repository.Save(_roulette);
        OnRouletteChanged?.Invoke();
        return true;
    }
}
