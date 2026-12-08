using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 출석 보상 표가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const int Gold = (int)CurrencyType.Gold;

    private readonly List<AttendanceRewardTableSO> _tables = new();

    [TearDown]
    public void DestroyTables()
    {
        foreach (AttendanceRewardTableSO table in _tables)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    [Test]
    public void 재화_종류와_수량이_올바르면_같은_값의_Currency를_돌려준다()
    {
        // 준비: 젬 30개인 보상 칸을 만든다.
        AttendanceRewardSpec spec =
            JsonUtility.FromJson<AttendanceRewardSpec>(CreateSpecJson((int)CurrencyType.Gem, 30d));

        // 실행: 보상을 읽는다.
        Currency reward = spec.Reward;

        // 확인: 젬 30개여야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 30d)));
    }

    [Test]
    public void 항목_7개를_넣으면_넣은_순서대로_7개를_돌려준다()
    {
        // 준비: 수량이 1부터 7까지인 보상 표를 만든다.
        double[] amounts = { 1d, 2d, 3d, 4d, 5d, 6d, 7d };
        AttendanceRewardTableSO table = CreateTable(amounts);

        // 실행: 항목의 수량을 순서대로 읽는다.
        double[] actual = table.Specs.Select(spec => spec.Reward.Amount).ToArray();

        // 확인: 넣은 순서와 같아야 한다.
        Assert.That(actual, Is.EqualTo(amounts));
    }

    [Test]
    public void 항목_7개의_재화와_수량이_올바르면_예외가_나지_않는다()
    {
        // 준비: 골드와 젬이 섞인 7칸짜리 보상 표를 만든다.
        int gem = (int)CurrencyType.Gem;
        AttendanceRewardTableSO table = CreateTable(
            CreateSpecJson(Gold, 100d), CreateSpecJson(Gold, 200d), CreateSpecJson(gem, 5d),
            CreateSpecJson(Gold, 400d), CreateSpecJson(Gold, 500d), CreateSpecJson(gem, 10d),
            CreateSpecJson(gem, 50d));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 예외가 없어야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 항목이_0개면_InvalidOperationException이_난다()
    {
        // 준비: 빈 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(Array.Empty<double>());

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 항목이_6개면_InvalidOperationException이_난다()
    {
        // 준비: 6칸짜리 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(1d, 1d, 1d, 1d, 1d, 1d);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 항목이_8개면_InvalidOperationException이_난다()
    {
        // 준비: 8칸짜리 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(1d, 1d, 1d, 1d, 1d, 1d, 1d, 1d);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 수량이_0인_항목이_있으면_InvalidOperationException이_난다()
    {
        // 준비: 첫 칸의 수량이 0인 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(0d, 1d, 1d, 1d, 1d, 1d, 1d);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 일곱_번째_항목만_수량이_0이면_InvalidOperationException이_난다()
    {
        // 준비: 마지막 칸의 수량이 0인 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(1d, 1d, 1d, 1d, 1d, 1d, 0d);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 모든_수량이_1이면_예외가_나지_않는다()
    {
        // 준비: 모든 칸의 수량이 1인 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(1d, 1d, 1d, 1d, 1d, 1d, 1d);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 예외가 없어야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 수량이_음수인_항목이_있으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 첫 칸의 수량이 음수인 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(-1d, 1d, 1d, 1d, 1d, 1d, 1d);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(validate);
    }

    [Test]
    public void 정의되지_않은_재화_종류가_있으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 첫 칸의 재화 종류가 정의되지 않은 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTableWithFirstType(99);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(validate);
    }

    [Test]
    public void 재화_종류가_CurrencyType_Count면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 첫 칸의 재화 종류가 Count인 보상 표를 만든다.
        AttendanceRewardTableSO table = CreateTableWithFirstType((int)CurrencyType.Count);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(validate);
    }

    [Test]
    public void 수량이_NaN이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 수량이 NaN인 보상 칸을 만든다.
        AttendanceRewardSpec spec = JsonUtility.FromJson<AttendanceRewardSpec>(CreateSpecJson(Gold, double.NaN));

        // 실행: 보상을 읽는다.
        TestDelegate read = () => _ = spec.Reward;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    [Test]
    public void 수량이_무한대면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 수량이 무한대인 보상 칸을 만든다.
        AttendanceRewardSpec spec =
            JsonUtility.FromJson<AttendanceRewardSpec>(CreateSpecJson(Gold, double.PositiveInfinity));

        // 실행: 보상을 읽는다.
        TestDelegate read = () => _ = spec.Reward;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(read);
    }

    // 직렬화 필드를 JSON으로 채워, 기획 값 클래스를 고치지 않고 스펙을 만든다.
    private static string CreateSpecJson(int currencyType, double amount)
    {
        return "{\"_currencyType\":" + currencyType
            + ",\"_amount\":" + amount.ToString(CultureInfo.InvariantCulture) + "}";
    }

    private AttendanceRewardTableSO CreateTable(params string[] specJsons)
    {
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite("{\"_specs\":[" + string.Join(",", specJsons) + "]}", table);
        _tables.Add(table);
        return table;
    }

    private AttendanceRewardTableSO CreateTable(params double[] goldAmounts)
    {
        return CreateTable(goldAmounts.Select(amount => CreateSpecJson(Gold, amount)).ToArray());
    }

    private AttendanceRewardTableSO CreateTableWithFirstType(int currencyType)
    {
        string[] specJsons = Enumerable.Repeat(CreateSpecJson(Gold, 1d), Attendance.CycleLength).ToArray();
        specJsons[0] = CreateSpecJson(currencyType, 1d);
        return CreateTable(specJsons);
    }
}
