using Cysharp.Threading.Tasks;

// 모든 퀘스트 줄에서 달성한 단계를 한 번에 받도록 서버에 요청한다.
public class ClaimAllQuestsUseCase
{
    public bool CanExecute()
    {
        return QuestManager.Instance.HasClaimable;
    }

    public async UniTask<bool> ExecuteAsync()
    {
        if (!CanExecute())
        {
            return false;
        }

        return await PlayerDataManager.Instance.Queue.SendCommandAsync("/player/quest/claim", "{\"_all\":true}") != null;
    }
}
