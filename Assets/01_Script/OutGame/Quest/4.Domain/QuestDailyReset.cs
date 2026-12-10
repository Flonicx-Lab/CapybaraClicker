using System;

// 마지막으로 퀘스트를 초기화한 날짜를 보관하고 하루가 지났는지 판정한다.
public class QuestDailyReset
{
    public QuestDailyReset(DateTime lastResetDate)
    {
        LastResetDate = lastResetDate.Date;
    }

    public DateTime LastResetDate { get; private set; }

    // 날짜를 과거로 돌려도 초기화하지 않도록 뒤로 갈 때만 새 날로 본다.
    public bool IsNewDay(DateTime today)
    {
        return today.Date > LastResetDate;
    }

    public bool TryAdvance(DateTime today)
    {
        if (!IsNewDay(today))
        {
            return false;
        }

        LastResetDate = today.Date;
        return true;
    }

    public static TimeSpan CalculateTimeUntilReset(DateTime now)
    {
        return now.Date.AddDays(1) - now;
    }
}
