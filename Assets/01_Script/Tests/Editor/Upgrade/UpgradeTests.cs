using System;
using NUnit.Framework;
using UnityEngine;

// 업그레이드 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class UpgradeTests
{
    private const int MaxLevel = 5;

    [Test]
    public void 레벨_0이면_비용은_기본_비용이다()
    {
        // 준비: 기본 비용 100인 업그레이드를 레벨 0으로 만든다.
        var upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 현재 비용을 읽는다.
        double cost = upgrade.CurrentCost.Amount;

        // 확인: 기본 비용이어야 한다.
        Assert.That(cost, Is.EqualTo(100d));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 비용 증가율 1.5인 업그레이드를 레벨 0으로 만든다.
        var upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 레벨을 하나 올리고 비용을 읽는다.
        upgrade.TryLevelUp();
        double cost = upgrade.CurrentCost.Amount;

        // 확인: 기본 비용에 증가율이 한 번 곱해져야 한다.
        Assert.That(cost, Is.EqualTo(150d).Within(1e-9));
    }

    [Test]
    public void 레벨이_3이면_효과는_레벨당_효과의_3배다()
    {
        // 준비: 레벨당 효과 2인 업그레이드를 레벨 3으로 만든다.
        var upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 현재 효과를 읽는다.
        double effect = upgrade.CurrentEffect;

        // 확인: 레벨당 효과 곱하기 레벨이어야 한다.
        Assert.That(effect, Is.EqualTo(6d));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨인 업그레이드를 만든다.
        var upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비와 실행: 레벨 -1로 만든다.
        TestDelegate create = () => new Upgrade(CreateSpec(), -1);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비와 실행: 최대 레벨보다 1 큰 레벨로 만든다.
        TestDelegate create = () => new Upgrade(CreateSpec(), MaxLevel + 1);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    // 직렬화 필드를 JSON으로 채워, 기획 값 클래스를 고치지 않고 스펙을 만든다.
    private static UpgradeSpec CreateSpec()
    {
        string json = "{\"_type\":0,\"_costCurrencyType\":0,\"_baseCost\":100,\"_costGrowthRate\":1.5,"
            + "\"_effectPerLevel\":2,\"_maxLevel\":" + MaxLevel + "}";
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }
}
