using System;
using System.Globalization;
using UnityEngine;

// PlayerPrefs를 사용해 계정(이메일)마다 출석 기록을 저장하고 불러온다.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _claimCountKey;
    private readonly string _lastClaimDateKey;

    public PlayerPrefsAttendanceRepository(string email)
    {
        _claimCountKey = $"{email}_Attendance_ClaimCount";
        _lastClaimDateKey = $"{email}_Attendance_LastClaimDate";
    }

    public Attendance Load()
    {
        string saved = PlayerPrefs.GetString(_lastClaimDateKey, string.Empty);
        bool hasDate = DateTime.TryParseExact(
            saved, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastClaimDate);

        return new Attendance(PlayerPrefs.GetInt(_claimCountKey, 0), hasDate ? lastClaimDate : DateTime.MinValue);
    }

    public void Save(Attendance attendance)
    {
        PlayerPrefs.SetInt(_claimCountKey, attendance.ClaimCount);
        PlayerPrefs.SetString(
            _lastClaimDateKey, attendance.LastClaimDate.ToString(DateFormat, CultureInfo.InvariantCulture));

        // 강제 종료로 중복 수령하거나 보상을 잃지 않도록 바로 쓴다. 직전에 지급한 재화도 함께 기록된다.
        PlayerPrefs.Save();
    }
}
