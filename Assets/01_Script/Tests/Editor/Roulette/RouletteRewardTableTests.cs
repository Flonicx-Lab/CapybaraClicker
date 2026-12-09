using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 룰렛 보상 표가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class RouletteRewardTableTests
{
    private static readonly double[] s_gemAmounts = { 1d, 2d, 3d, 5d, 10d, 30d };
    private static readonly int[] s_weights = { 30, 25, 20, 15, 8, 2 };

    private readonly List<RouletteRewardTableSO> _tables = new();

    [TearDown]
    public void DestroyTables()
    {
        foreach (RouletteRewardTableSO table in _tables)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    [Test]
    public void 젬_5개로_만들면_Currency_Gem_5를_돌려준다()
    {
        // 준비: 젬 5개인 보상 칸을 만든다.
        RouletteRewardSpec spec = JsonUtility.FromJson<RouletteRewardSpec>(CreateSpecJson(5d, 1));

        // 실행: 보상을 읽는다.
        Currency reward = spec.Reward;

        // 확인: 젬 5개여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 5d)));
    }

    [Test]
    public void 칸_6개를_넣으면_넣은_순서대로_6개를_돌려준다()
    {
        // 준비: 젬이 1, 2, 3, 5, 10, 30인 보상 표를 만든다.
        RouletteRewardTableSO table = CreateTable(CreateStandardSpecJsons());

        // 실행: 칸의 젬 수량을 순서대로 읽는다.
        double[] actual = table.Specs.Select(spec => spec.Reward.Amount).ToArray();

        // 확인: 넣은 순서와 같아야 한다.
        Assert.That(actual, Is.EqualTo(s_gemAmounts));
    }

    [Test]
    public void 가중치가_30_25_20_15_8_2이면_100이다()
    {
        // 준비: 가중치가 30, 25, 20, 15, 8, 2인 보상 표를 만든다.
        RouletteRewardTableSO table = CreateTable(CreateStandardSpecJsons());

        // 실행: 가중치 합을 읽는다.
        int totalWeight = table.TotalWeight;

        // 확인: 100이어야 한다.
        Assert.That(totalWeight, Is.EqualTo(100));
    }

    [Test]
    public void 젬_1_2_3_5_10_30과_가중치_30_25_20_15_8_2인_6칸이면_예외가_나지_않는다()
    {
        // 준비: 제안 값 그대로 보상 표를 만든다.
        RouletteRewardTableSO table = CreateTable(CreateStandardSpecJsons());

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 예외가 없어야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 칸이_5개면_InvalidOperationException이_난다()
    {
        // 준비: 5칸짜리 보상 표를 만든다.
        RouletteRewardTableSO table = CreateTable(CreateStandardSpecJsons().Take(5).ToArray());

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 칸이_7개면_InvalidOperationException이_난다()
    {
        // 준비: 7칸짜리 보상 표를 만든다.
        string[] specJsons = CreateStandardSpecJsons().Append(CreateSpecJson(1d, 1)).ToArray();
        RouletteRewardTableSO table = CreateTable(specJsons);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 첫_칸의_젬이_0이면_InvalidOperationException이_난다()
    {
        // 준비: 첫 칸의 젬이 0인 보상 표를 만든다.
        string[] specJsons = CreateStandardSpecJsons();
        specJsons[0] = CreateSpecJson(0d, s_weights[0]);
        RouletteRewardTableSO table = CreateTable(specJsons);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 마지막_칸의_가중치만_0이면_InvalidOperationException이_난다()
    {
        // 준비: 마지막 칸의 가중치만 0인 보상 표를 만든다.
        string[] specJsons = CreateStandardSpecJsons();
        specJsons[5] = CreateSpecJson(s_gemAmounts[5], 0);
        RouletteRewardTableSO table = CreateTable(specJsons);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 첫_칸의_가중치가_음수면_InvalidOperationException이_난다()
    {
        // 준비: 첫 칸의 가중치가 음수인 보상 표를 만든다.
        string[] specJsons = CreateStandardSpecJsons();
        specJsons[0] = CreateSpecJson(s_gemAmounts[0], -1);
        RouletteRewardTableSO table = CreateTable(specJsons);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 첫_칸의_젬이_음수면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 첫 칸의 젬이 음수인 보상 표를 만든다.
        string[] specJsons = CreateStandardSpecJsons();
        specJsons[0] = CreateSpecJson(-1d, s_weights[0]);
        RouletteRewardTableSO table = CreateTable(specJsons);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(validate);
    }

    // 직렬화 필드를 JSON으로 채워, 기획 값 클래스를 고치지 않고 칸을 만든다.
    private static string CreateSpecJson(double gemAmount, int weight)
    {
        return "{\"_gemAmount\":" + gemAmount.ToString(CultureInfo.InvariantCulture)
            + ",\"_weight\":" + weight + "}";
    }

    private static string[] CreateStandardSpecJsons()
    {
        return s_gemAmounts.Select((gemAmount, i) => CreateSpecJson(gemAmount, s_weights[i])).ToArray();
    }

    private RouletteRewardTableSO CreateTable(string[] specJsons)
    {
        RouletteRewardTableSO table = ScriptableObject.CreateInstance<RouletteRewardTableSO>();
        JsonUtility.FromJsonOverwrite("{\"_specs\":[" + string.Join(",", specJsons) + "]}", table);
        _tables.Add(table);
        return table;
    }
}
