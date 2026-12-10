using System;
using NUnit.Framework;

// 퀘스트 초기화 날짜가 자정 기준으로 넘어가고 과거 날짜로는 넘어가지 않는지 확인하는 테스트.
public class QuestDailyResetTests
{
    private static readonly DateTime s_today = new(2026, 12, 10);
    private static readonly DateTime s_yesterday = new(2026, 12, 9);

    [Test]
    public void 마지막_날짜가_어제면_true이고_마지막_날짜가_오늘이_된다()
    {
        // 준비: 어제 초기화한 상태를 만든다.
        var dailyReset = new QuestDailyReset(s_yesterday);

        // 실행: 오늘로 넘긴다.
        bool isAdvanced = dailyReset.TryAdvance(s_today);

        // 확인: 넘어가고 마지막 날짜가 오늘이어야 한다.
        Assert.That(isAdvanced, Is.True);
        Assert.That(dailyReset.LastResetDate, Is.EqualTo(s_today));
    }

    [Test]
    public void 마지막_날짜가_오늘이면_false이고_그대로다()
    {
        // 준비: 오늘 초기화한 상태를 만든다.
        var dailyReset = new QuestDailyReset(s_today);

        // 실행: 오늘 오후로 넘긴다.
        bool isAdvanced = dailyReset.TryAdvance(s_today.AddHours(15));

        // 확인: 넘어가지 않아야 한다.
        Assert.That(isAdvanced, Is.False);
        Assert.That(dailyReset.LastResetDate, Is.EqualTo(s_today));
    }

    [Test]
    public void 마지막_날짜가_오늘인데_어제로_확인하면_false이고_그대로다()
    {
        // 준비: 오늘 초기화한 상태를 만든다.
        var dailyReset = new QuestDailyReset(s_today);

        // 실행: 기기 날짜를 어제로 돌린 것처럼 넘긴다.
        bool isAdvanced = dailyReset.TryAdvance(s_yesterday);

        // 확인: 넘어가지 않고 마지막 날짜가 오늘이어야 한다.
        Assert.That(isAdvanced, Is.False);
        Assert.That(dailyReset.LastResetDate, Is.EqualTo(s_today));
    }

    [Test]
    public void 오늘_23시_59분_59초는_새_날이_아니고_다음날_0시는_새_날이다()
    {
        // 준비: 오늘 초기화한 상태를 만든다.
        var dailyReset = new QuestDailyReset(s_today);

        // 실행: 자정 직전과 자정을 확인한다.
        bool isNewDayBeforeMidnight = dailyReset.IsNewDay(s_today.AddDays(1).AddSeconds(-1));
        bool isNewDayAtMidnight = dailyReset.IsNewDay(s_today.AddDays(1));

        // 확인: 자정부터 새 날이어야 한다.
        Assert.That(isNewDayBeforeMidnight, Is.False);
        Assert.That(isNewDayAtMidnight, Is.True);
    }

    [Test]
    public void 오후_10시_30분_15초면_자정까지_1시간_29분_45초다()
    {
        // 준비: 22:30:15를 만든다.
        DateTime now = s_today.Add(new TimeSpan(22, 30, 15));

        // 실행: 자정까지 남은 시간을 구한다.
        TimeSpan remaining = QuestDailyReset.CalculateTimeUntilReset(now);

        // 확인: 1:29:45여야 한다.
        Assert.That(remaining, Is.EqualTo(new TimeSpan(1, 29, 45)));
    }

    [Test]
    public void 자정_정각이면_다음_자정까지_24시간이다()
    {
        // 준비: 00:00:00을 만든다.
        DateTime now = s_today;

        // 실행: 자정까지 남은 시간을 구한다.
        TimeSpan remaining = QuestDailyReset.CalculateTimeUntilReset(now);

        // 확인: 24시간이어야 한다.
        Assert.That(remaining, Is.EqualTo(TimeSpan.FromHours(24)));
    }
}
