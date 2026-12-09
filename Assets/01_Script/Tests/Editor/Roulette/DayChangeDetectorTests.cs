using System;
using NUnit.Framework;

// 날짜가 바뀌었는지 감지하는 규칙을 확인하는 테스트.
public class DayChangeDetectorTests
{
    private static readonly DateTime s_today = new(2026, 12, 9);

    [Test]
    public void 같은_날짜로_부르면_false이다()
    {
        // 준비: 오늘을 기준으로 감지기를 만든다.
        var detector = new DayChangeDetector(s_today);

        // 실행: 같은 날짜로 확인한다.
        bool changed = detector.TryDetectChange(s_today);

        // 확인: 바뀌지 않았어야 한다.
        Assert.That(changed, Is.False);
    }

    [Test]
    public void 다음_날로_부르면_true이고_같은_날로_다시_부르면_false이다()
    {
        // 준비: 오늘을 기준으로 감지기를 만든다.
        var detector = new DayChangeDetector(s_today);
        DateTime tomorrow = s_today.AddDays(1);

        // 실행: 다음 날로 두 번 확인한다.
        bool first = detector.TryDetectChange(tomorrow);
        bool second = detector.TryDetectChange(tomorrow);

        // 확인: 처음만 true여야 한다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
    }

    [Test]
    public void 같은_날짜에서_시각만_다르면_false이다()
    {
        // 준비: 자정 직후로 감지기를 만든다.
        var detector = new DayChangeDetector(new DateTime(2026, 12, 9, 0, 0, 1));

        // 실행: 같은 날 23시 59분으로 확인한다.
        bool changed = detector.TryDetectChange(new DateTime(2026, 12, 9, 23, 59, 59));

        // 확인: 바뀌지 않았어야 한다.
        Assert.That(changed, Is.False);
    }

    [Test]
    public void 날짜가_과거로_바뀌어도_true이다()
    {
        // 준비: 오늘을 기준으로 감지기를 만든다.
        var detector = new DayChangeDetector(s_today);

        // 실행: 어제로 확인한다.
        bool changed = detector.TryDetectChange(s_today.AddDays(-1));

        // 확인: 화면을 갱신해야 하므로 true여야 한다.
        Assert.That(changed, Is.True);
    }
}
