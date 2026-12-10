using System;
using NUnit.Framework;
using UnityEngine;

// 퀘스트 줄의 진행도와 받은 단계 수를 이메일별, 줄별로 저장하고 불러오는 규칙을 확인하는 테스트.
public class PlayerPrefsQuestRepositoryTests
{
    private const string EmailA = "quest.test.a@test.local";
    private const string EmailB = "quest.test.b@test.local";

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
    public void 저장값이_없으면_진행도_0_수령_단계_0이다()
    {
        // 준비: 저장값이 없는 이메일의 저장소를 만든다.
        var repository = new PlayerPrefsQuestRepository(EmailA);

        // 실행: 클릭 줄을 불러온다.
        Quest quest = repository.Load(QuestTestData.CreateSpec(QuestType.Click));

        // 확인: 진행도 0, 수령 단계 0이어야 한다.
        Assert.That(quest.Progress, Is.EqualTo(0d));
        Assert.That(quest.ClaimedStepCount, Is.EqualTo(0));
    }

    [Test]
    public void 진행도_67_수령_단계_1을_저장하고_불러오면_같은_값이다()
    {
        // 준비: 진행도 67, 수령 단계 1인 클릭 줄을 저장한다.
        QuestSpec spec = QuestTestData.CreateSpec(QuestType.Click);
        new PlayerPrefsQuestRepository(EmailA).Save(new Quest(spec, 67d, 1));

        // 실행: 새 저장소로 불러온다.
        Quest loaded = new PlayerPrefsQuestRepository(EmailA).Load(spec);

        // 확인: 같은 값이어야 한다.
        Assert.That(loaded.Progress, Is.EqualTo(67d));
        Assert.That(loaded.ClaimedStepCount, Is.EqualTo(1));
    }

    [Test]
    public void 한_이메일에_저장해도_다른_이메일은_진행도_0이다()
    {
        // 준비: A 이메일에 진행도 67인 클릭 줄을 저장한다.
        QuestSpec spec = QuestTestData.CreateSpec(QuestType.Click);
        new PlayerPrefsQuestRepository(EmailA).Save(new Quest(spec, 67d, 1));

        // 실행: B 이메일로 불러온다.
        Quest loaded = new PlayerPrefsQuestRepository(EmailB).Load(spec);

        // 확인: 진행도 0, 수령 단계 0이어야 한다.
        Assert.That(loaded.Progress, Is.EqualTo(0d));
        Assert.That(loaded.ClaimedStepCount, Is.EqualTo(0));
    }

    [Test]
    public void 클릭_줄을_저장해도_골드_줄은_진행도_0이다()
    {
        // 준비: 클릭 줄에 진행도 67을 저장한다.
        var repository = new PlayerPrefsQuestRepository(EmailA);
        repository.Save(new Quest(QuestTestData.CreateSpec(QuestType.Click), 67d, 1));

        // 실행: 골드 줄을 불러온다.
        Quest loaded = repository.Load(QuestTestData.CreateSpec(QuestType.GoldEarned));

        // 확인: 진행도 0이어야 한다.
        Assert.That(loaded.Progress, Is.EqualTo(0d));
    }

    [Test]
    public void 수령_단계_저장값이_9면_5로_맞춘다()
    {
        // 준비: 클릭 줄을 저장한 뒤 수령 단계 저장값을 9로 덮어쓴다.
        QuestSpec spec = QuestTestData.CreateSpec(QuestType.Click);
        var repository = new PlayerPrefsQuestRepository(EmailA);
        repository.Save(new Quest(spec, 67d, 1));
        PlayerPrefs.SetInt($"{EmailA}_Quest_{QuestType.Click}_Claimed", 9);

        // 실행: 불러온다.
        Quest loaded = repository.Load(spec);

        // 확인: 단계 수 5로 맞춰져야 한다.
        Assert.That(loaded.ClaimedStepCount, Is.EqualTo(5));
    }

    [Test]
    public void 초기화_날짜_저장값이_없으면_DateTime_MinValue다()
    {
        // 준비: 저장값이 없는 이메일의 저장소를 만든다.
        var repository = new PlayerPrefsQuestRepository(EmailA);

        // 실행: 초기화 날짜를 불러온다.
        DateTime resetDate = repository.LoadResetDate();

        // 확인: 가장 이른 날짜여야 한다.
        Assert.That(resetDate, Is.EqualTo(DateTime.MinValue));
    }

    [Test]
    public void 초기화_날짜_2026_12_10을_저장하고_불러오면_같은_날짜다()
    {
        // 준비: 2026-12-10을 저장한다.
        var date = new DateTime(2026, 12, 10);
        new PlayerPrefsQuestRepository(EmailA).SaveResetDate(date);

        // 실행: 새 저장소로 불러온다.
        DateTime loaded = new PlayerPrefsQuestRepository(EmailA).LoadResetDate();

        // 확인: 같은 날짜여야 한다.
        Assert.That(loaded, Is.EqualTo(date));
    }

    private static void DeleteKeys(string email)
    {
        PlayerPrefs.DeleteKey($"{email}_Quest_ResetDate");
        foreach (QuestType type in System.Enum.GetValues(typeof(QuestType)))
        {
            PlayerPrefs.DeleteKey($"{email}_Quest_{type}_Progress");
            PlayerPrefs.DeleteKey($"{email}_Quest_{type}_Claimed");
        }
    }
}
