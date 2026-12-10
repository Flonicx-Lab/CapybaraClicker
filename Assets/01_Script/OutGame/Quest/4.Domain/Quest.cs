using System;
using System.Collections.Generic;

// 퀘스트 한 줄의 하루 누적 진행도와 받은 단계 수를 보관하고 단계 수령 규칙을 지킨다.
public class Quest : IReadOnlyQuest
{
    public Quest(QuestSpec spec, double progress = 0d, int claimedStepCount = 0)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "퀘스트 스펙은 null일 수 없습니다.");
        }

        ValidateAmount(progress, nameof(progress));
        if (claimedStepCount < 0 || claimedStepCount > spec.Steps.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(claimedStepCount), claimedStepCount, "받은 단계 수는 0 이상 단계 수 이하여야 합니다.");
        }

        Spec = spec;
        Progress = progress;
        ClaimedStepCount = claimedStepCount;
    }

    public QuestSpec Spec { get; }
    public QuestType Type => Spec.Type;
    public double Progress { get; private set; }
    public int ClaimedStepCount { get; private set; }
    public bool IsCompleted => ClaimedStepCount >= Spec.Steps.Count;

    // 모두 받은 뒤에도 마지막 단계를 보여 줘야 해서 마지막 단계에 멈춘다.
    public QuestStepSpec CurrentStep => Spec.Steps[Math.Min(ClaimedStepCount, Spec.Steps.Count - 1)];
    public double DisplayProgress => Math.Min(Progress, CurrentStep.Target);
    public bool CanClaim => !IsCompleted && Progress >= CurrentStep.Target;

    public void AddProgress(double amount)
    {
        ValidateAmount(amount, nameof(amount));
        Progress += amount;
    }

    public bool TryClaim(out Currency reward)
    {
        if (!CanClaim)
        {
            reward = default;
            return false;
        }

        reward = CurrentStep.Reward;
        ClaimedStepCount++;
        return true;
    }

    public List<Currency> ClaimAll()
    {
        var rewards = new List<Currency>();
        while (TryClaim(out Currency reward))
        {
            rewards.Add(reward);
        }

        return rewards;
    }

    // 달성하고 못 받은 단계가 초기화로 사라지지 않게 먼저 모두 받는다.
    public List<Currency> CloseDay()
    {
        List<Currency> rewards = ClaimAll();
        Progress = 0d;
        ClaimedStepCount = 0;
        return rewards;
    }

    private static void ValidateAmount(double amount, string paramName)
    {
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0d)
        {
            throw new ArgumentOutOfRangeException(paramName, amount, "진행도는 0 이상의 유한한 수여야 합니다.");
        }
    }
}
