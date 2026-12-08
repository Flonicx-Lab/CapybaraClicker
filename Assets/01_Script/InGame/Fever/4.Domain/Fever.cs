using System;

// 직접 클릭 횟수로 피버 게이지를 채우는 규칙을 맡는다.
public class Fever : IReadOnlyFever
{
    public Fever(int requiredClickCount)
    {
        if (requiredClickCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(requiredClickCount), requiredClickCount, "피버에 필요한 클릭 수는 1 이상이어야 합니다.");
        }

        RequiredClickCount = requiredClickCount;
    }

    public int ClickCount { get; private set; }
    public int RequiredClickCount { get; }
    public bool IsGaugeFull => ClickCount >= RequiredClickCount;

    public void RecordManualClick()
    {
        if (IsGaugeFull)
        {
            return;
        }

        ClickCount++;
    }
}
