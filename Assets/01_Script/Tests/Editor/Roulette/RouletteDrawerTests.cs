using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 룰렛 당첨 칸을 누적 가중치로 고르는 규칙을 확인하는 테스트.
public class RouletteDrawerTests
{
    private static readonly int[] s_weights = { 30, 25, 20, 15, 8, 2 };

    [Test]
    public void Roll이_0이면_칸_0이다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: roll 0으로 뽑는다.
        int slot = RouletteDrawer.Draw(specs, 0d);

        // 확인: 첫 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(0));
    }

    [Test]
    public void Roll이_29_99이면_칸_0이다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 첫 칸 경계 바로 아래인 29.99로 뽑는다.
        int slot = RouletteDrawer.Draw(specs, 29.99d);

        // 확인: 첫 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(0));
    }

    [Test]
    public void Roll이_30이면_칸_1이다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 첫 칸 경계인 30으로 뽑는다.
        int slot = RouletteDrawer.Draw(specs, 30d);

        // 확인: 두 번째 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(1));
    }

    [Test]
    public void Roll이_54_99이면_칸_1이다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 두 번째 칸 경계 바로 아래인 54.99로 뽑는다.
        int slot = RouletteDrawer.Draw(specs, 54.99d);

        // 확인: 두 번째 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(1));
    }

    [Test]
    public void Roll이_55이면_칸_2다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 두 번째 칸 경계인 55로 뽑는다.
        int slot = RouletteDrawer.Draw(specs, 55d);

        // 확인: 세 번째 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(2));
    }

    [Test]
    public void Roll이_99_99이면_칸_5다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 가중치 합 바로 아래인 99.99로 뽑는다.
        int slot = RouletteDrawer.Draw(specs, 99.99d);

        // 확인: 마지막 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(5));
    }

    [Test]
    public void Roll이_음수면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 음수 roll로 뽑는다.
        TestDelegate draw = () => RouletteDrawer.Draw(specs, -0.01d);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(draw);
    }

    [Test]
    public void Roll이_TotalWeight_100과_같으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 6칸을 만든다.
        IReadOnlyList<RouletteRewardSpec> specs = CreateSpecs();

        // 실행: 가중치 합과 같은 100으로 뽑는다.
        TestDelegate draw = () => RouletteDrawer.Draw(specs, 100d);

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(draw);
    }

    // 직렬화 필드를 JSON으로 채워, 기획 값 클래스를 고치지 않고 칸을 만든다.
    private static IReadOnlyList<RouletteRewardSpec> CreateSpecs()
    {
        return s_weights.Select(weight => JsonUtility.FromJson<RouletteRewardSpec>(
            "{\"_gemAmount\":1,\"_weight\":" + weight.ToString(CultureInfo.InvariantCulture) + "}")).ToList();
    }
}
