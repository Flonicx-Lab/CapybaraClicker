using System.Collections.Generic;

// 모든 퀘스트 줄에서 달성한 단계를 한 번에 받고 그 보상을 재화로 지급한다.
public class ClaimAllQuestsUseCase
{
    public bool CanExecute()
    {
        return QuestManager.Instance.HasClaimable;
    }

    public bool Execute()
    {
        List<Currency> rewards = QuestManager.Instance.ClaimAll();
        foreach (Currency reward in rewards)
        {
            CurrencyManager.Instance.Add(reward.Type, reward.Amount);
        }

        return rewards.Count > 0;
    }
}
