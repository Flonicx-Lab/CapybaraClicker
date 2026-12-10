using System.Collections.Generic;

// 날짜가 지나면 퀘스트 하루를 닫아 받지 않은 단계 보상을 지급하고 처음 상태로 돌린다.
public class ResetDailyQuestsUseCase
{
    public bool CanExecute()
    {
        return QuestManager.Instance.IsDayOver;
    }

    public void Execute()
    {
        List<Currency> rewards = QuestManager.Instance.CloseDay();
        foreach (Currency reward in rewards)
        {
            CurrencyManager.Instance.Add(reward.Type, reward.Amount);
        }
    }
}
