using System;
using NUnit.Framework;
using UnityEngine;

// 출석 기록의 재생성과 계정별 분리를 검증한다.
public class PlayerPrefsAttendanceRepositoryTests
{
    private string _email;

    [SetUp]
    public void SetUp()
    {
        _email = "attendance.test." + Guid.NewGuid().ToString("N") + "@test.local";
    }

    [TearDown]
    public void TearDown()
    {
        PlayerPrefs.DeleteKey(_email + "_Attendance_Date");
        PlayerPrefs.DeleteKey(_email + "_Attendance_Count");
        PlayerPrefs.Save();
    }

    [Test]
    public void 저장한_기록을_다시_불러와도_당일_중복_수령을_막는다()
    {
        var today = new DateTime(2026, 12, 10);
        var attendance = new Attendance(today.AddDays(-1), 1);
        attendance.TryClaim(today);
        new PlayerPrefsAttendanceRepository(_email).Save(attendance);
        Attendance loaded = new PlayerPrefsAttendanceRepository(_email).Load();
        Assert.That(loaded.ClaimedCount, Is.EqualTo(2));
        Assert.That(loaded.LastClaimedDate, Is.EqualTo(today));
        Assert.That(loaded.TryClaim(today), Is.False);
        Assert.That(loaded.CanClaim(today.AddDays(1)), Is.True);
    }

    [Test]
    public void 다른_계정에는_수령_기록이_적용되지_않는다()
    {
        var today = new DateTime(2026, 12, 10);
        new PlayerPrefsAttendanceRepository(_email).Save(new Attendance(today, 2));
        Attendance other = new PlayerPrefsAttendanceRepository(_email + ".other").Load();
        Assert.That(other.ClaimedCount, Is.Zero);
        Assert.That(other.CanClaim(today), Is.True);
    }
}
