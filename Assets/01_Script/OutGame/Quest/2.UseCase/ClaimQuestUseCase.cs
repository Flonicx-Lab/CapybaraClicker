// 퀘스트 줄의 현재 단계를 받고 그 보상을 재화로 지급한다.
public class ClaimQuestUseCase
{
    public bool CanExecute(QuestType type)
    {
        return QuestManager.Instance.Get(type).CanClaim;
    }

    public bool Execute(QuestType type)
    {
        if (!QuestManager.Instance.TryClaim(type, out Currency reward))
        {
            return false;
        }

        CurrencyManager.Instance.Add(reward.Type, reward.Amount);
        return true;
    }
}
