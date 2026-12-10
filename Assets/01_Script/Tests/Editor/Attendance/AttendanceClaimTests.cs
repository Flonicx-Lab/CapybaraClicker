using System;
using NUnit.Framework;

// 출석 수령의 날짜 제한과 일차 진행을 검증한다.
public class AttendanceClaimTests
{
    private static readonly DateTime s_today = new(2026, 12, 10);

    [Test]
    public void 첫_수령은_1일차이고_같은_날_다시_받을_수_없다()
    {
        var attendance = new Attendance(DateTime.MinValue, 0);
        Assert.That(attendance.GetDayIndex(s_today), Is.Zero);
        Assert.That(attendance.TryClaim(s_today), Is.True);
        Assert.That(attendance.TryClaim(s_today.AddHours(23)), Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(s_today));
    }

    [Test]
    public void 다음_날에는_2일차를_받을_수_있다()
    {
        var attendance = new Attendance(s_today, 1);
        DateTime tomorrow = s_today.AddDays(1);
        Assert.That(attendance.GetDayIndex(tomorrow), Is.EqualTo(1));
        Assert.That(attendance.TryClaim(tomorrow), Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void 날짜를_과거로_돌려도_수령할_수_없다()
    {
        var attendance = new Attendance(s_today, 1);
        Assert.That(attendance.TryClaim(s_today.AddDays(-1)), Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 미접속_기간에는_보상_일차를_건너뛰지_않는다()
    {
        var attendance = new Attendance(s_today, 1);
        Assert.That(attendance.GetDayIndex(s_today.AddDays(5)), Is.EqualTo(1));
    }

    [Test]
    public void 수령한_당일에는_받은_일차를_유지한다()
    {
        var attendance = new Attendance(s_today.AddDays(-1), 1);
        attendance.TryClaim(s_today);
        Assert.That(attendance.GetDayIndex(s_today), Is.EqualTo(1));
    }

    [Test]
    public void 일곱째_보상을_받은_다음_날에는_1일차부터_다시_시작한다()
    {
        var attendance = new Attendance(s_today.AddDays(-1), 6);
        Assert.That(attendance.GetDayIndex(s_today), Is.EqualTo(6));
        Assert.That(attendance.TryClaim(s_today), Is.True);
        Assert.That(attendance.GetDayIndex(s_today), Is.EqualTo(6));
        Assert.That(attendance.IsClaimed(6, s_today), Is.True);
        Assert.That(attendance.CanClaim(s_today), Is.False);
        DateTime tomorrow = s_today.AddDays(1);
        Assert.That(attendance.GetDayIndex(tomorrow), Is.Zero);
        Assert.That(attendance.IsClaimed(0, tomorrow), Is.False);
        Assert.That(attendance.TryClaim(tomorrow), Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(8));
        Assert.That(attendance.IsClaimed(0, tomorrow), Is.True);
        Assert.That(attendance.IsClaimed(1, tomorrow), Is.False);
    }
}
