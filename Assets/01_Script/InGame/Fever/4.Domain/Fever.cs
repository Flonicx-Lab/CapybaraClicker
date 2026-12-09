using System;

// 직접 클릭으로 게이지를 채우고 피버의 발동과 지속 시간을 정한다.
public class Fever : IReadOnlyFever
{
    private readonly double _activeMultiplier;

    public Fever(int requiredClickCount, float duration, double activeMultiplier)
    {
        if (requiredClickCount < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(requiredClickCount), requiredClickCount, "피버에 필요한 클릭 수는 1 이상이어야 합니다.");
        }

        if (duration <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), duration, "피버 지속 시간은 0보다 커야 합니다.");
        }

        if (activeMultiplier < 1d)
        {
            throw new ArgumentOutOfRangeException(
                nameof(activeMultiplier), activeMultiplier, "피버 배율은 1 이상이어야 합니다.");
        }

        RequiredClickCount = requiredClickCount;
        Duration = duration;
        _activeMultiplier = activeMultiplier;
    }

    public int ClickCount { get; private set; }
    public int RequiredClickCount { get; }
    public bool IsActive => ClickCount >= RequiredClickCount;
    public float Duration { get; }
    public float RemainingTime { get; private set; }
    public double DamageMultiplier => IsActive ? _activeMultiplier : 1d;

    public void RecordManualClick()
    {
        if (IsActive)
        {
            return;
        }

        ClickCount++;
        if (IsActive)
        {
            RemainingTime = Duration;
        }
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
        {
            return;
        }

        RemainingTime = Math.Max(0f, RemainingTime - deltaTime);
        if (RemainingTime <= 0f)
        {
            ClickCount = 0;
        }
    }
}
