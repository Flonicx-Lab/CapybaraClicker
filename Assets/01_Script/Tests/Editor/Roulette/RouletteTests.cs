using System;
using NUnit.Framework;

// 룰렛의 하루 사용 횟수 제한 규칙을 확인하는 테스트.
public class RouletteTests
{
    private static readonly DateTime s_today = new(2026, 12, 9);

    [Test]
    public void 새_값이면_남은_횟수는_3이다()
    {
        // 준비: 0회 쓴 룰렛을 만든다.
        var roulette = new Roulette(DateTime.MinValue, 0);

        // 실행: 남은 횟수를 확인한다.
        int remaining = roulette.GetRemaining(s_today);

        // 확인: 3이어야 한다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 쓰지_않은_상태에서_쓰면_true이고_남은_횟수는_2이다()
    {
        // 준비: 0회 쓴 룰렛을 만든다.
        var roulette = new Roulette(DateTime.MinValue, 0);

        // 실행: 한 번 쓴다.
        bool used = roulette.TryUse(s_today);

        // 확인: 성공하고 남은 횟수가 2여야 한다.
        Assert.That(used, Is.True);
        Assert.That(roulette.GetRemaining(s_today), Is.EqualTo(2));
    }

    [Test]
    public void 시각이_섞인_오늘로_쓰면_마지막_사용_날짜는_날짜_부분이고_횟수는_1이다()
    {
        // 준비: 0회 쓴 룰렛과 오후 3시 25분이 섞인 오늘을 만든다.
        var roulette = new Roulette(DateTime.MinValue, 0);
        var todayWithTime = new DateTime(2026, 12, 9, 15, 25, 0);

        // 실행: 한 번 쓴다.
        roulette.TryUse(todayWithTime);

        // 확인: 날짜 부분만 남고 횟수는 1이어야 한다.
        Assert.That(roulette.LastUsedDate, Is.EqualTo(s_today));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
    }

    [Test]
    public void 두_번_쓴_뒤_한_번_더_쓰면_true이고_남은_횟수는_0이다()
    {
        // 준비: 오늘 2회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 2);

        // 실행: 한 번 더 쓴다.
        bool used = roulette.TryUse(s_today);

        // 확인: 성공하고 남은 횟수가 0이어야 한다.
        Assert.That(used, Is.True);
        Assert.That(roulette.GetRemaining(s_today), Is.EqualTo(0));
    }

    [Test]
    public void 세_번_쓴_상태에서_쓰면_false이고_횟수와_남은_횟수는_그대로다()
    {
        // 준비: 오늘 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 3);

        // 실행: 한 번 더 쓰려 한다.
        bool used = roulette.TryUse(s_today);

        // 확인: 실패하고 사용 횟수 3, 남은 횟수 0이 그대로여야 한다.
        Assert.That(used, Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
        Assert.That(roulette.GetRemaining(s_today), Is.EqualTo(0));
    }

    [Test]
    public void 생성자에_횟수_3을_넣으면_예외_없이_남은_횟수는_0이다()
    {
        // 준비: 없음.
        // 실행: 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 3);

        // 확인: 남은 횟수가 0이어야 한다.
        Assert.That(roulette.GetRemaining(s_today), Is.EqualTo(0));
    }

    [Test]
    public void 생성자에_음수_횟수를_넣으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 없음.
        // 실행과 확인: 횟수 -1로 만들면 예외가 나야 한다.
        Assert.That(() => new Roulette(s_today, -1), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void 생성자에_횟수_4를_넣으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 없음.
        // 실행과 확인: 횟수 4로 만들면 예외가 나야 한다.
        Assert.That(() => new Roulette(s_today, 4), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void 어제_3회_썼고_오늘_확인하면_남은_횟수는_3이다()
    {
        // 준비: 어제 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today.AddDays(-1), 3);

        // 실행: 오늘로 확인한다.
        int remaining = roulette.GetRemaining(s_today);

        // 확인: 3으로 복구되어야 한다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 어제_3회_쓴_상태에서_오늘_쓰면_true이고_횟수는_1이며_마지막_사용_날짜는_오늘이다()
    {
        // 준비: 어제 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today.AddDays(-1), 3);

        // 실행: 오늘 한 번 쓴다.
        bool used = roulette.TryUse(s_today);

        // 확인: 성공하고 횟수는 새로 세어 1, 날짜는 오늘이어야 한다.
        Assert.That(used, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastUsedDate, Is.EqualTo(s_today));
    }

    [Test]
    public void 오늘_1회_썼고_어제_날짜로_확인하면_남은_횟수는_2_그대로다()
    {
        // 준비: 오늘 1회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 1);

        // 실행: 어제 날짜로 확인한다.
        int remaining = roulette.GetRemaining(s_today.AddDays(-1));

        // 확인: 늘지 않고 2여야 한다.
        Assert.That(remaining, Is.EqualTo(2));
    }

    [Test]
    public void 오늘_3회_썼고_내일_날짜로_확인하면_남은_횟수는_3이다()
    {
        // 준비: 오늘 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 3);

        // 실행: 내일 날짜로 확인한다.
        int remaining = roulette.GetRemaining(s_today.AddDays(1));

        // 확인: 3으로 복구되어야 한다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 마지막_사용일이_내일이고_3회_썼을_때_오늘_확인하면_남은_횟수는_0_그대로다()
    {
        // 준비: 마지막 사용일이 내일이고 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today.AddDays(1), 3);

        // 실행: 오늘 날짜로 확인한다.
        int remaining = roulette.GetRemaining(s_today);

        // 확인: 늘지 않고 0이어야 한다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 오늘_3회_썼고_내일_0시_0분_1초면_3이고_오늘_23시_59분_59초면_0이다()
    {
        // 준비: 오늘 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 3);

        // 실행: 자정 직전과 직후로 확인한다.
        int beforeMidnight = roulette.GetRemaining(new DateTime(2026, 12, 9, 23, 59, 59));
        int afterMidnight = roulette.GetRemaining(new DateTime(2026, 12, 10, 0, 0, 1));

        // 확인: 직전은 0, 직후는 3이어야 한다.
        Assert.That(beforeMidnight, Is.EqualTo(0));
        Assert.That(afterMidnight, Is.EqualTo(3));
    }

    [Test]
    public void 오늘_3회_쓴_뒤_어제_날짜로_쓰려_하면_false이다()
    {
        // 준비: 오늘 3회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 3);

        // 실행: 어제 날짜로 쓰려 한다.
        bool used = roulette.TryUse(s_today.AddDays(-1));

        // 확인: 실패해야 한다.
        Assert.That(used, Is.False);
    }

    [Test]
    public void 오늘_1회_쓴_상태에서_어제_날짜로_쓰면_true이고_마지막_사용_날짜는_오늘_그대로이며_횟수는_2이다()
    {
        // 준비: 오늘 1회 쓴 룰렛을 만든다.
        var roulette = new Roulette(s_today, 1);

        // 실행: 어제 날짜로 한 번 쓴다.
        bool used = roulette.TryUse(s_today.AddDays(-1));

        // 확인: 성공하고 날짜는 뒤로 가지 않고 횟수는 2여야 한다.
        Assert.That(used, Is.True);
        Assert.That(roulette.LastUsedDate, Is.EqualTo(s_today));
        Assert.That(roulette.UsedCount, Is.EqualTo(2));
    }
}
