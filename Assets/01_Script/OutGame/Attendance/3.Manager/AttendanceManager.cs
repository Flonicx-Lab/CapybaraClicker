using System;
using UnityEngine;

// 보상 저장소에서 출석 보상을 불러오고 일차별 보상을 알려 준다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private string _url = "http://10.20.0.2:8000/tables/attendance_reward";
    [SerializeField] private AttendanceRewardTableSO _rewardTable; // 연결하면 서버 요청 없이 이 표를 쓴다

    private Currency[] _rewards;
    private Attendance _attendance;
    private IAttendanceRepository _repository;
    private IAttendanceRewardRepository _rewardRepository;
    private DayChangeDetector _dayChangeDetector;

    public event Action OnAttendanceChanged;

    public bool IsLoaded => _rewards != null && _attendance != null;
    public bool CanClaim => IsLoaded && _attendance.CanClaim(DateTime.Today);
    public int DayIndex => _attendance.GetDayIndex(DateTime.Today);

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            return;
        }

        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);
        _rewardRepository = CreateRewardRepository();
        _attendance = _repository.Load();
        _dayChangeDetector = new DayChangeDetector(DateTime.Today);
    }

    private async void Start()
    {
        if (Instance != this || _attendance == null)
        {
            return;
        }

        try
        {
            _rewards = await _rewardRepository.LoadAsync(destroyCancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception exception)
        {
            Debug.LogError("출석 보상을 불러오지 못했습니다. 서버나 보상 표를 확인하세요. " + exception.Message, this);
            return;
        }

        OnAttendanceChanged?.Invoke();
    }

    private void Update()
    {
        if (_dayChangeDetector == null || !IsLoaded)
        {
            return;
        }

        if (_dayChangeDetector.TryDetectChange(DateTime.Today))
        {
            OnAttendanceChanged?.Invoke();
        }
    }

    public bool TryClaim(out Currency reward)
    {
        reward = default;
        if (!CanClaim)
        {
            return false;
        }

        reward = _rewards[DayIndex];
        return _attendance.TryClaim(DateTime.Today);
    }

    public void SaveClaim()
    {
        _repository.Save(_attendance);
        OnAttendanceChanged?.Invoke();
    }

    public bool IsClaimed(int dayIndex)
    {
        return _attendance.IsClaimed(dayIndex, DateTime.Today);
    }

    public Currency GetReward(int dayIndex)
    {
        if (!IsLoaded)
        {
            throw new InvalidOperationException("출석 보상 로딩이 끝난 뒤 보상을 조회하세요.");
        }

        return _rewards[dayIndex];
    }

    private IAttendanceRewardRepository CreateRewardRepository()
    {
        if (_rewardTable != null)
        {
            return new TableAttendanceRewardRepository(_rewardTable);
        }

        return new ServerAttendanceRewardRepository(_url);
    }
}