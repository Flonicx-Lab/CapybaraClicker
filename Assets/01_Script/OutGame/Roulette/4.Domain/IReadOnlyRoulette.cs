using System;

// 룰렛 사용 상태를 읽기만 하게 한다.
public interface IReadOnlyRoulette
{
    DateTime LastUsedDate { get; }
    int UsedCount { get; }
    int GetRemaining(DateTime today);
}
