using System;

// 재화 종류와 금액을 불변 값으로 묶어 연산과 비교를 제공한다.
public readonly struct Currency : IEquatable<Currency>, IComparable<Currency>
{
    public CurrencyType Type { get; }
    public double Amount { get; }
    public bool IsZero => Amount == 0d;

    public Currency(CurrencyType type, double amount)
    {
        if (!Enum.IsDefined(typeof(CurrencyType), type) || type == CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "유효하지 않은 재화 종류입니다.");
        }

        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "재화 금액은 0 이상의 유한한 수여야 합니다.");
        }

        Type = type;
        Amount = amount == 0d ? 0d : amount;
    }

    public bool Equals(Currency other)
    {
        return Type == other.Type && Amount.Equals(other.Amount);
    }

    public override bool Equals(object obj)
    {
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Amount);
    }

    public int CompareTo(Currency other)
    {
        EnsureSameType(other);
        return Amount.CompareTo(other.Amount);
    }

    public override string ToString()
    {
        return Amount.ToFormattedString();
    }

    public static bool operator ==(Currency left, Currency right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(Currency left, Currency right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Currency left, Currency right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        return left.CompareTo(right) >= 0;
    }

    public static Currency operator +(Currency left, Currency right)
    {
        left.EnsureSameType(right);
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        left.EnsureSameType(right);
        double result = left.Amount - right.Amount;
        return new Currency(left.Type, result < 0d ? 0d : result);
    }

    public static Currency operator *(Currency currency, double multiplier)
    {
        return Multiply(currency, multiplier);
    }

    public static Currency operator *(double multiplier, Currency currency)
    {
        return Multiply(currency, multiplier);
    }

    private static Currency Multiply(Currency currency, double multiplier)
    {
        if (double.IsNaN(multiplier) || double.IsInfinity(multiplier) || multiplier < 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(multiplier), multiplier, "배율은 0 이상의 유한한 수여야 합니다.");
        }

        return new Currency(currency.Type, currency.Amount * multiplier);
    }

    private void EnsureSameType(Currency other)
    {
        if (Type != other.Type)
        {
            throw new InvalidOperationException("서로 다른 재화 종류는 연산하거나 비교할 수 없습니다.");
        }
    }
}
