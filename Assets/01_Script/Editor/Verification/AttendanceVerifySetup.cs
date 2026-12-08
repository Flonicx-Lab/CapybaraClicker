using System;
using UnityEngine.SceneManagement;

// 검증용 계정을 7일차 수령 직전 상태로 만들고 게임 씬을 연다.
public static class AttendanceVerifySetup
{
    private const string Email = "verify.attendance@test.local";
    private const string Password = "verify1234";

    [VerifySetup("AttendanceDay7")]
    private static string PrepareDay7()
    {
        new LogInOrRegisterUseCase().Execute(Email, Password);
        DateTime yesterday = DateTime.Today.AddDays(-1);
        new PlayerPrefsAttendanceRepository(Email).Save(new Attendance(Attendance.CycleLength - 1, yesterday));
        SceneManager.LoadScene("GameScene");
        return $"{Email} 계정을 7일차 수령 직전으로 만들었습니다.";
    }
}
