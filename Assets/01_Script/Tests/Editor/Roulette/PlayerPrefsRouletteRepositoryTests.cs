using System;
using NUnit.Framework;
using UnityEngine;

// 룰렛 사용 날짜와 횟수를 이메일별로 저장하고 불러오는 규칙을 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    private const string EmailA = "roulette.test.a@test.local";
    private const string EmailB = "roulette.test.b@test.local";

    private static readonly DateTime s_today = new(2026, 12, 9);

    [SetUp]
    public void SetUp()
    {
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [TearDown]
    public void TearDown()
    {
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [Test]
    public void 저장값이_없으면_횟수는_0이고_남은_횟수는_3이다()
    {
        // 준비: 저장값이 없는 이메일의 저장소를 만든다.
        var repository = new PlayerPrefsRouletteRepository(EmailA);

        // 실행: 불러온다.
        Roulette roulette = repository.Load();

        // 확인: 횟수 0, 남은 횟수 3이어야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(0));
        Assert.That(roulette.GetRemaining(s_today), Is.EqualTo(3));
    }

    [Test]
    public void 날짜와_횟수를_저장하고_불러오면_같은_값이다()
    {
        // 준비: 오늘 2회 쓴 룰렛을 저장한다.
        var repository = new PlayerPrefsRouletteRepository(EmailA);
        repository.Save(new Roulette(s_today, 2));

        // 실행: 새 저장소로 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 날짜와 횟수가 같아야 한다.
        Assert.That(loaded.LastUsedDate, Is.EqualTo(s_today));
        Assert.That(loaded.UsedCount, Is.EqualTo(2));
    }

    [Test]
    public void 한_이메일에_저장해도_다른_이메일은_0회다()
    {
        // 준비: A 이메일에 오늘 3회 쓴 룰렛을 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new Roulette(s_today, 3));

        // 실행: B 이메일로 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailB).Load();

        // 확인: B는 0회여야 한다.
        Assert.That(loaded.UsedCount, Is.EqualTo(0));
    }

    [Test]
    public void 횟수가_4로_저장돼_있으면_3으로_읽는다()
    {
        // 준비: 횟수 키에 4를 직접 넣는다.
        PlayerPrefs.SetInt($"{EmailA}_Roulette_Count", 4);
        var repository = new PlayerPrefsRouletteRepository(EmailA);

        // 실행: 불러온다.
        Roulette loaded = repository.Load();

        // 확인: 3으로 맞춰져야 한다.
        Assert.That(loaded.UsedCount, Is.EqualTo(3));
    }

    [Test]
    public void 날짜_문자열이_깨져_있으면_날짜는_MinValue이다()
    {
        // 준비: 날짜 키에 날짜가 아닌 문자열을 직접 넣는다.
        PlayerPrefs.SetString($"{EmailA}_Roulette_Date", "날짜아님");
        PlayerPrefs.SetInt($"{EmailA}_Roulette_Count", 1);
        var repository = new PlayerPrefsRouletteRepository(EmailA);

        // 실행: 불러온다.
        Roulette loaded = repository.Load();

        // 확인: 날짜는 MinValue이고 횟수는 그대로 1이어야 한다.
        Assert.That(loaded.LastUsedDate, Is.EqualTo(DateTime.MinValue));
        Assert.That(loaded.UsedCount, Is.EqualTo(1));
    }

    private static void DeleteKeys(string email)
    {
        PlayerPrefs.DeleteKey($"{email}_Roulette_Date");
        PlayerPrefs.DeleteKey($"{email}_Roulette_Count");
    }
}
