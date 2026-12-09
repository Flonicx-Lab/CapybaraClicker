using System;

// 마지막 사용 날짜와 그날 쓴 횟수를 보관하고 하루 사용 횟수를 제한한다.
public class Roulette : IReadOnlyRoulette
{
    public const int DailyLimit = 3;

    public Roulette(DateTime lastUsedDate, int usedCount)
    {
        if (usedCount < 0 || usedCount > DailyLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, "사용 횟수는 0 이상 하루 제한 이하여야 합니다.");
        }

        LastUsedDate = lastUsedDate.Date;
        UsedCount = usedCount;
    }

    public DateTime LastUsedDate { get; private set; }
    public int UsedCount { get; private set; }

    public int GetRemaining(DateTime today)
    {
        // 날짜가 과거로 돌아가도 횟수는 늘지 않는다.
        return IsNewDay(today) ? DailyLimit : DailyLimit - UsedCount;
    }

    public bool TryUse(DateTime today)
    {
        if (GetRemaining(today) <= 0)
        {
            return false;
        }

        if (IsNewDay(today))
        {
            UsedCount = 0;
            LastUsedDate = today.Date;
        }

        UsedCount++;
        return true;
    }

    private bool IsNewDay(DateTime today)
    {
        return today.Date > LastUsedDate;
    }
}
