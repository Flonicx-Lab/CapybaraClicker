using Cysharp.Threading.Tasks;

// 퀘스트 줄의 현재 단계 수령을 서버에 요청한다.
public class ClaimQuestUseCase
{
    public bool CanExecute(QuestType type)
    {
        return QuestManager.Instance.CanClaim(type);
    }

    public async UniTask<bool> ExecuteAsync(QuestType type)
    {
        if (!CanExecute(type))
        {
            return false;
        }

        string body = "{\"_type\":" + (int)type + "}";
        return await PlayerDataManager.Instance.Queue.SendCommandAsync("/player/quest/claim", body) != null;
    }
}
