using System;
using System.Globalization;

// 큰 숫자를 K, M, B 등 단위 접미사가 붙은 문자열로 변환한다.
public static class NumberExtension
{
    private static readonly string[] s_units =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return "0";
        }

        bool isNegative = value < 0d;
        double absValue = Math.Abs(value);

        if (absValue < 1000d)
        {
            double roundedSmall = Math.Round(absValue, 0, MidpointRounding.AwayFromZero);
            if (roundedSmall < 1000d)
            {
                string smallText = roundedSmall.ToString("0", CultureInfo.InvariantCulture);
                return isNegative && roundedSmall > 0d ? "-" + smallText : smallText;
            }

            absValue = roundedSmall;
        }

        int unitIndex = 0;
        double scaled = absValue;

        while (scaled >= 1000d && unitIndex < s_units.Length - 1)
        {
            scaled /= 1000d;
            unitIndex++;
        }

        int decimals = GetDecimalPlaces(scaled);
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);

        if (rounded >= 1000d && unitIndex < s_units.Length - 1)
        {
            scaled = rounded / 1000d;
            unitIndex++;
            decimals = GetDecimalPlaces(scaled);
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }
        else if (decimals == 2 && rounded >= 10d)
        {
            decimals = 1;
            rounded = Math.Round(scaled, 1, MidpointRounding.AwayFromZero);
        }
        else if (decimals == 1 && rounded >= 100d)
        {
            decimals = 0;
            rounded = Math.Round(scaled, 0, MidpointRounding.AwayFromZero);
        }

        string format = decimals switch
        {
            0 => "F0",
            1 => "F1",
            _ => "F2"
        };

        string result = rounded.ToString(format, CultureInfo.InvariantCulture) + s_units[unitIndex];
        return isNegative ? "-" + result : result;
    }

    private static int GetDecimalPlaces(double scaledValue)
    {
        if (scaledValue >= 100d)
        {
            return 0;
        }

        if (scaledValue >= 10d)
        {
            return 1;
        }

        return 2;
    }
}
