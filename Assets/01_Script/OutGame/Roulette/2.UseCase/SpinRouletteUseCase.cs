using Cysharp.Threading.Tasks;

// 룰렛 돌리기를 서버에 요청하고 서버가 뽑은 칸을 돌려준다.
public class SpinRouletteUseCase
{
    private const int FailedSlot = -1;

    public bool CanExecute()
    {
        return RouletteManager.Instance.CanSpin;
    }

    // 요청하지 못했거나 서버가 거절하면 -1을 돌려준다.
    public async UniTask<int> ExecuteAsync()
    {
        if (!CanExecute())
        {
            return FailedSlot;
        }

        PlayerLoadResponse response =
            await PlayerDataManager.Instance.Queue.SendCommandAsync("/player/roulette", "{}");
        return response == null ? FailedSlot : response.RouletteSlot;
    }
}
