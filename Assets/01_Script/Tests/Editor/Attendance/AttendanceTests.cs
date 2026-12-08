using System;
using NUnit.Framework;

// 출석 엔티티가 수령 규칙과 7일 반복을 지키는지 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime s_today = new(2026, 3, 10);

    [Test]
    public void 받은_적이_없으면_받을_수_있고_체크가_없다()
    {
        var attendance = new Attendance(0, DateTime.MinValue);

        Assert.That(attendance.CanClaim(s_today), Is.True);
        Assert.That(attendance.GetCheckedCount(s_today), Is.EqualTo(0));
    }

    [Test]
    public void 받은_당일에는_다시_받을_수_없다()
    {
        var attendance = new Attendance(0, DateTime.MinValue);
        attendance.TryClaim(s_today);

        bool isClaimed = attendance.TryClaim(s_today.AddHours(23));

        Assert.That(isClaimed, Is.False);
        Assert.That(attendance.ClaimCount, Is.EqualTo(1));
        Assert.That(attendance.GetCheckedCount(s_today), Is.EqualTo(1));
    }

    [Test]
    public void 다음_날에는_받을_수_있다()
    {
        var attendance = new Attendance(1, s_today);

        Assert.That(attendance.CanClaim(s_today.AddDays(1)), Is.True);
    }

    [Test]
    public void 마지막_수령보다_과거_날짜에는_받을_수_없다()
    {
        var attendance = new Attendance(1, s_today);

        Assert.That(attendance.CanClaim(s_today.AddDays(-1)), Is.False);
    }

    [Test]
    public void 며칠을_건너뛰어도_진행이_유지된다()
    {
        var attendance = new Attendance(3, s_today);
        DateTime later = s_today.AddDays(10);

        Assert.That(attendance.GetCheckedCount(later), Is.EqualTo(3));
        Assert.That(attendance.NextDayIndex, Is.EqualTo(3));
    }

    [Test]
    public void 일곱_번째를_받은_당일에는_일곱_칸이_체크된다()
    {
        var attendance = new Attendance(6, s_today.AddDays(-1));

        attendance.TryClaim(s_today);

        Assert.That(attendance.GetCheckedCount(s_today), Is.EqualTo(Attendance.CycleLength));
    }

    [Test]
    public void 일곱_번째를_받은_다음_날에는_1일차부터_다시_시작한다()
    {
        var attendance = new Attendance(Attendance.CycleLength, s_today);
        DateTime tomorrow = s_today.AddDays(1);

        Assert.That(attendance.GetCheckedCount(tomorrow), Is.EqualTo(0));
        Assert.That(attendance.NextDayIndex, Is.EqualTo(0));
    }

    [Test]
    public void 받은_횟수가_음수면_만들_수_없다()
    {
        TestDelegate create = () => new Attendance(-1, s_today);

        Assert.Throws<ArgumentOutOfRangeException>(create);
    }
}
