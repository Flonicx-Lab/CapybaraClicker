using System;
using System.Globalization;
using UnityEngine;

// 계정별 마지막 출석 수령 날짜와 누적 수령 횟수를 저장한다.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";
    private readonly string _dateKey;
    private readonly string _countKey;

    public PlayerPrefsAttendanceRepository(string email)
    {
        _dateKey = email + "_Attendance_Date";
        _countKey = email + "_Attendance_Count";
    }

    public void Save(Attendance attendance)
    {
        PlayerPrefs.SetString(_dateKey, attendance.LastClaimedDate.ToString(DateFormat, CultureInfo.InvariantCulture));
        PlayerPrefs.SetInt(_countKey, attendance.ClaimedCount);
        // 재화 지급이 메모리에 저장된 뒤 호출해 수령 기록과 함께 디스크에 반영한다.
        PlayerPrefs.Save();
    }

    public Attendance Load()
    {
        string savedDate = PlayerPrefs.GetString(_dateKey, string.Empty);
        if (!DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime lastClaimedDate))
        {
            lastClaimedDate = DateTime.MinValue;
        }

        int count = Math.Max(0, PlayerPrefs.GetInt(_countKey, 0));
        return new Attendance(lastClaimedDate, count);
    }
}
