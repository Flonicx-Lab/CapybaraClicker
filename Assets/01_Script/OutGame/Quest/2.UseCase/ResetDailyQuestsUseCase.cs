using Cysharp.Threading.Tasks;

// 날짜가 지나면 서버에 퀘스트 하루 초기화를 요청한다.
public class ResetDailyQuestsUseCase
{
    public bool CanExecute()
    {
        return QuestManager.Instance.IsDayOver;
    }

    public void Execute()
    {
        PlayerDataManager.Instance.Queue.SendCommandAsync("/player/quest/reset", "{}").Forget();
    }
}
