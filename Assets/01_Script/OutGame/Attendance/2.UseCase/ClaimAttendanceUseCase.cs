using Cysharp.Threading.Tasks;

// 오늘 출석 보상 수령을 서버에 요청한다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        return AttendanceManager.Instance.CanClaim;
    }

    public async UniTask<bool> ExecuteAsync()
    {
        if (!CanExecute())
        {
            return false;
        }

        return await PlayerDataManager.Instance.Queue.SendCommandAsync("/player/attendance", "{}") != null;
    }
}
