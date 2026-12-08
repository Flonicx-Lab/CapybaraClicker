using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 기록을 보관하고 수령이나 날짜 변경을 알린다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";
    private const float DateCheckInterval = 1f;

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private IAttendanceRepository _repository;
    private Attendance _attendance;
    private IDateProvider _dateProvider;
    private DateTime _checkedDate;

    public event Action OnAttendanceChanged;

    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);
    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);
    public int NextDayIndex => _attendance.NextDayIndex;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 로그인한 이메일이 없으면 저장 키를 만들 수 없으므로 로그인 씬으로 돌려보낸다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다. LoginScene에서 로그인한 뒤 플레이하세요.", this);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        _rewardTable.Validate();

        _dateProvider = new DeviceDateProvider();
        _checkedDate = _dateProvider.Today;
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);
        _attendance = _repository.Load();
    }

    private void Start()
    {
        StartCoroutine(DateChangeRoutine());
    }

    // 복귀 알림은 여기서만 낸다. 화면마다 감지하면 레드닷과 출석창이 서로 다른 때에 바뀐다.
    private void OnApplicationFocus(bool hasFocus)
    {
        // 로그인 씬으로 돌려보내는 중에는 출석 기록이 없다.
        if (!hasFocus || _attendance == null)
        {
            return;
        }

        NotifyDateChecked();
    }

    public Currency GetReward(int dayIndex)
    {
        return _rewardTable.Specs[dayIndex].Reward;
    }

    public bool TryClaim()
    {
        if (!_attendance.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        _repository.Save(_attendance);
        OnAttendanceChanged?.Invoke();
        return true;
    }

    // 게임을 켜 둔 채 자정이 지나도 화면이 바뀌어야 한다.
    private IEnumerator DateChangeRoutine()
    {
        var wait = new WaitForSecondsRealtime(DateCheckInterval);

        while (true)
        {
            yield return wait;

            if (_dateProvider.Today != _checkedDate)
            {
                NotifyDateChecked();
            }
        }
    }

    // 확인한 날짜를 함께 갱신해, 복귀 알림 뒤에 주기 확인이 같은 변경을 다시 알리지 않게 한다.
    private void NotifyDateChecked()
    {
        _checkedDate = _dateProvider.Today;
        OnAttendanceChanged?.Invoke();
    }
}
