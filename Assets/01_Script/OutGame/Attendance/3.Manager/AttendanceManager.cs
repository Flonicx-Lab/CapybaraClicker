using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// 서버 출석 보상을 불러오고 일차별 보상을 알려 준다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private string _url = "http://10.20.0.2:8000/tables/attendance_reward";

    private Currency[] _rewards;
    private Attendance _attendance;
    private IAttendanceRepository _repository;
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
        _attendance = _repository.Load();
        _dayChangeDetector = new DayChangeDetector(DateTime.Today);
    }

    private IEnumerator Start()
    {
        if (Instance != this || _attendance == null)
        {
            yield break;
        }

        using var request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("출석 CSV 요청에 실패했습니다. 서버와 주소를 확인하세요. " + request.error, this);
            yield break;
        }

        try
        {
            _rewards = AttendanceCsvParser.Parse(request.downloadHandler.text);
        }
        catch (Exception exception)
        {
            Debug.LogError("출석 CSV를 읽지 못했습니다. CSV 내용을 확인하세요. " + exception.Message, this);
            yield break;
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
            throw new InvalidOperationException("출석 CSV 로딩이 끝난 뒤 보상을 조회하세요.");
        }

        return _rewards[dayIndex];
    }
}
