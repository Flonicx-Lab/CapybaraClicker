using System;
using NUnit.Framework;

// 재화 값 객체가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // 준비와 실행: 음수 금액으로 만든다.
        TestDelegate create = () => new Currency(CurrencyType.Gold, -1d);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        var left = new Currency(CurrencyType.Gold, 100d);
        var right = new Currency(CurrencyType.Gold, 50d);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 합쳐져야 한다.
        Assert.That(result.Amount, Is.EqualTo(150d));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        var left = new Currency(CurrencyType.Gold, 100d);
        var right = new Currency(CurrencyType.Gold, 30d);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 줄어야 한다.
        Assert.That(result.Amount, Is.EqualTo(70d));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 뺄 금액이 더 큰 재화 둘을 만든다.
        var left = new Currency(CurrencyType.Gold, 30d);
        var right = new Currency(CurrencyType.Gold, 100d);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 0이어야 한다.
        Assert.That(result.Amount, Is.EqualTo(0d));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 종류가 다른 재화 둘을 만든다.
        var gold = new Currency(CurrencyType.Gold, 100d);
        var gem = new Currency(CurrencyType.Gem, 100d);

        // 실행: 더한다.
        TestDelegate add = () => _ = gold + gem;

        // 확인: 연산할 수 없다는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(add);
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 종류와 금액이 같은 재화 둘을 만든다.
        var first = new Currency(CurrencyType.Gold, 100d);
        var second = new Currency(CurrencyType.Gold, 100d);

        // 실행: 같은지 비교한다.
        bool result = first == second;

        // 확인: 같아야 한다.
        Assert.That(result, Is.True);
    }
}
