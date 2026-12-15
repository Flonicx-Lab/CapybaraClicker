using System;
using UnityEngine;

// 서버 JSON을 검증하고 일차순 출석 보상으로 변환한다.
public static class AttendanceJsonParser
{
    public static Currency[] Parse(string json)
    {
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);
        var currencies = new Currency[Attendance.CycleLength];
        bool[] assignedDays = new bool[Attendance.CycleLength];
        foreach (AttendanceReward reward in table.rewards)
        {
            if (reward.day < 1 || reward.day > Attendance.CycleLength || assignedDays[reward.day - 1])
            {
                throw new InvalidOperationException("출석 보상의 day는 1~7이며 중복되지 않아야 합니다.");
            }

            var currency = new Currency(Enum.Parse<CurrencyType>(reward.type), reward.amount);
            if (currency.IsZero)
            {
                throw new InvalidOperationException("출석 보상의 amount는 0보다 커야 합니다.");
            }

            currencies[reward.day - 1] = currency;
            assignedDays[reward.day - 1] = true;
        }

        if (table.rewards.Count != Attendance.CycleLength)
        {
            throw new InvalidOperationException("출석 보상에는 1~7일차가 모두 있어야 합니다.");
        }

        return currencies;
    }
}
