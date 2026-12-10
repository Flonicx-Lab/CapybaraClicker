using System;
using System.Globalization;
using System.IO;
using CsvHelper;

// 서버 CSV를 검증하고 일차순 출석 보상으로 변환한다.
public static class AttendanceCsvParser
{
    public static Currency[] Parse(string text)
    {
        var rewards = new Currency[Attendance.CycleLength];
        bool[] assignedDays = new bool[Attendance.CycleLength];
        int count = 0;
        using var reader = new StringReader(text);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        csv.Read();
        csv.ReadHeader();
        while (csv.Read())
        {
            int day = csv.GetField<int>("day");
            if (day < 1 || day > Attendance.CycleLength || assignedDays[day - 1])
            {
                throw new InvalidOperationException("출석 CSV의 day는 1~7이며 중복되지 않아야 합니다.");
            }

            CurrencyType type = csv.GetField<CurrencyType>("type");
            double amount = csv.GetField<double>("amount");
            var reward = new Currency(type, amount);
            if (reward.IsZero)
            {
                throw new InvalidOperationException("출석 CSV의 amount는 0보다 커야 합니다.");
            }

            rewards[day - 1] = reward;
            assignedDays[day - 1] = true;
            count++;
        }

        if (count != Attendance.CycleLength)
        {
            throw new InvalidOperationException("출석 CSV에는 1~7일차 보상이 모두 있어야 합니다.");
        }

        return rewards;
    }
}
