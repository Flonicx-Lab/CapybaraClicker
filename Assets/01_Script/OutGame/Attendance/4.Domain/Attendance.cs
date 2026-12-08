using System;

// 받은 횟수와 마지막 수령 날짜로 출석 수령 가능 여부와 칸 진행을 계산한다.
public class Attendance
{
    public const int CycleLength = 7;

    public int ClaimCount { get; private set; }

    // 받은 적이 없으면 DateTime.MinValue다.
    public DateTime LastClaimDate { get; private set; }

    public int NextDayIndex => ClaimCount % CycleLength;

    public Attendance(int claimCount, DateTime lastClaimDate)
    {
        if (claimCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(claimCount), claimCount, "받은 횟수는 0 이상이어야 합니다.");
        }

        ClaimCount = claimCount;
        LastClaimDate = lastClaimDate.Date;
    }

    // 기기 날짜를 과거로 돌려도 다시 받지 못하도록 "다른 날"이 아니라 "이후 날"만 허용한다.
    public bool CanClaim(DateTime today)
    {
        return today.Date > LastClaimDate;
    }

    public bool TryClaim(DateTime today)
    {
        if (!CanClaim(today))
        {
            return false;
        }

        ClaimCount++;
        LastClaimDate = today.Date;
        return true;
    }

    // 7일차를 받은 날에는 7칸을 모두 체크하고, 다음 날부터 새 주기의 0칸으로 보인다.
    public int GetCheckedCount(DateTime today)
    {
        if (ClaimCount == 0 || CanClaim(today))
        {
            return NextDayIndex;
        }

        return (ClaimCount - 1) % CycleLength + 1;
    }
}
