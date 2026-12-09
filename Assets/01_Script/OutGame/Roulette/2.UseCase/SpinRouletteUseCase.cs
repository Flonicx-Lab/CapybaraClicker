using System;
using UnityEngine;

// 룰렛 횟수를 차감하고 당첨 칸을 정해 그 칸의 젬을 지급한다.
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        return RouletteManager.Instance.GetRemaining() > 0;
    }

    public int Execute()
    {
        if (!RouletteManager.Instance.TryUse())
        {
            throw new InvalidOperationException("오늘 남은 룰렛 횟수가 없습니다.");
        }

        RouletteRewardTableSO table = RouletteManager.Instance.RewardTable;

        // 정수 버전만 최댓값을 포함하지 않아 RouletteDrawer.Draw의 범위와 맞다.
        int roll = UnityEngine.Random.Range(0, table.TotalWeight);
        int slot = RouletteDrawer.Draw(table.Specs, roll);

        Currency reward = table.Specs[slot].Reward;
        CurrencyManager.Instance.Add(reward.Type, reward.Amount);
        return slot;
    }
}
