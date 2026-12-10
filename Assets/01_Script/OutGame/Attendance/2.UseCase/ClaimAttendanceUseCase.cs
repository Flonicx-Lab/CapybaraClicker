// 출석 수령을 확정하고 재화를 지급한 뒤 수령 기록을 저장한다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        return AttendanceManager.Instance.CanClaim && CurrencyManager.Instance != null;
    }

    public bool Execute()
    {
        if (!CanExecute() || !AttendanceManager.Instance.TryClaim(out Currency reward))
        {
            return false;
        }

        // 재화 변경 이벤트가 다시 수령을 요청해도 위에서 날짜를 먼저 확정했으므로 중복 지급되지 않는다.
        CurrencyManager.Instance.Add(reward.Type, reward.Amount);
        AttendanceManager.Instance.SaveClaim();
        return true;
    }
}
