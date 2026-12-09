using System;
using System.Collections.Generic;

// 누적 가중치로 당첨 칸 번호를 고른다.
public static class RouletteDrawer
{
    public static int Draw(IReadOnlyList<RouletteRewardSpec> specs, double roll)
    {
        if (roll < 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, "roll은 0 이상이어야 합니다.");
        }

        double cumulativeWeight = 0d;
        for (int i = 0; i < specs.Count; i++)
        {
            cumulativeWeight += specs[i].Weight;
            if (roll < cumulativeWeight)
            {
                return i;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(roll), roll, "roll은 가중치 합보다 작아야 합니다.");
    }
}
