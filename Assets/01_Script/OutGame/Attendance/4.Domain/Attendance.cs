using System;

// 출석 수령 날짜와 진행도를 보관하고 같은 날짜의 중복 수령을 막는다.
public class Attendance
{
    public const int CycleLength = 7;

    public DateTime LastClaimedDate { get; private set; }
    public int ClaimedCount { get; private set; }

    public Attendance(DateTime lastClaimedDate, int claimedCount)
    {
        if (claimedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount));
        }

        LastClaimedDate = lastClaimedDate.Date;
        ClaimedCount = claimedCount;
    }

    public bool CanClaim(DateTime today)
    {
        return today.Date > LastClaimedDate;
    }

    public int GetDayIndex(DateTime today)
    {
        int count = ClaimedCount;
        if (today.Date <= LastClaimedDate && count > 0)
        {
            count--;
        }

        return count % CycleLength;
    }

    public bool IsClaimed(int dayIndex, DateTime today)
    {
        int count = ClaimedCount % CycleLength;
        bool isCycleCompletedToday = ClaimedCount > 0 && count == 0 && today.Date <= LastClaimedDate;
        return isCycleCompletedToday || dayIndex < count;
    }

    public bool TryClaim(DateTime today)
    {
        if (!CanClaim(today))
        {
            return false;
        }

        LastClaimedDate = today.Date;
        ClaimedCount++;
        return true;
    }
}
