// 오늘의 출석 보상을 지급하고 출석을 기록하는 유스케이스다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        if (!CanExecute())
        {
            return false;
        }

        // 출석을 기록하면 저장이 디스크에 반영되므로 재화를 먼저 더한다.
        Currency reward = AttendanceManager.Instance.GetReward(AttendanceManager.Instance.NextDayIndex);
        CurrencyManager.Instance.Add(reward.Type, reward.Amount);
        return AttendanceManager.Instance.TryClaim();
    }
}
