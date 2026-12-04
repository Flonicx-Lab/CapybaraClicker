using System;

// 업그레이드 스펙과 현재 레벨을 보관하며 비용과 효과를 계산한다.
public class Upgrade : IEquatable<Upgrade>, IReadOnlyUpgrade
{
    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        Validate(spec, level);
        Spec = spec;
        Level = level;
    }

    public UpgradeSpec Spec { get; }
    public UpgradeType Type => Spec.Type;
    public int Level { get; private set; }
    public bool IsMaxLevel => Level >= Spec.MaxLevel;
    public double CurrentEffect => Spec.EffectPerLevel * Level;
    public Currency CurrentCost => new(Spec.CostCurrencyType, Spec.BaseCost * Math.Pow(Spec.CostGrowthRate, Level));

    public bool Equals(Upgrade other)
    {
        if (other is null)
        {
            return false;
        }

        return Type == other.Type;
    }

    public bool TryLevelUp()
    {
        if (IsMaxLevel)
        {
            return false;
        }

        Level++;
        return true;
    }

    public override bool Equals(object obj)
    {
        return obj is Upgrade other && Equals(other);
    }

    public override int GetHashCode()
    {
        return (int)Type;
    }

    private static void Validate(UpgradeSpec spec, int level)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "업그레이드 스펙은 null일 수 없습니다.");
        }

        if (!Enum.IsDefined(typeof(UpgradeType), spec.Type))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.Type, "유효하지 않은 업그레이드 종류입니다.");
        }

        if (!Enum.IsDefined(typeof(CurrencyType), spec.CostCurrencyType) || spec.CostCurrencyType == CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.CostCurrencyType, "유효하지 않은 비용 재화 종류입니다.");
        }

        if (double.IsNaN(spec.BaseCost) || double.IsInfinity(spec.BaseCost) || spec.BaseCost <= 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.BaseCost, "기본 비용은 0보다 큰 유한한 수여야 합니다.");
        }

        if (double.IsNaN(spec.CostGrowthRate) || double.IsInfinity(spec.CostGrowthRate) || spec.CostGrowthRate <= 1d)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.CostGrowthRate, "비용 증가율은 1보다 큰 유한한 수여야 합니다.");
        }

        if (double.IsNaN(spec.EffectPerLevel) || double.IsInfinity(spec.EffectPerLevel) || spec.EffectPerLevel <= 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.EffectPerLevel, "레벨당 효과는 0보다 큰 유한한 수여야 합니다.");
        }

        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.MaxLevel, "최대 레벨은 0보다 커야 합니다.");
        }

        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, "레벨은 0 이상 최대 레벨 이하여야 합니다.");
        }
    }
}