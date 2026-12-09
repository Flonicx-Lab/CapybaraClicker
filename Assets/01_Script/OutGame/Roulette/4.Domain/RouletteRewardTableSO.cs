using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 칸별 보상 목록을 보관하는 스크립터블 오브젝트다.
[CreateAssetMenu(menuName = "Roulette/Roulette Reward Table", fileName = "SO_RouletteRewardTable")]
public class RouletteRewardTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    [SerializeField] private List<RouletteRewardSpec> _specs = new();

    public IReadOnlyList<RouletteRewardSpec> Specs => _specs;

    public int TotalWeight
    {
        get
        {
            int totalWeight = 0;
            foreach (RouletteRewardSpec spec in _specs)
            {
                totalWeight += spec.Weight;
            }

            return totalWeight;
        }
    }

    public void Validate()
    {
        if (_specs.Count != SlotCount)
        {
            throw new InvalidOperationException(
                $"룰렛 보상이 {_specs.Count}개입니다. 보상 표에 {SlotCount}개를 입력하세요.");
        }

        foreach (RouletteRewardSpec spec in _specs)
        {
            if (spec.Reward.IsZero)
            {
                throw new InvalidOperationException("룰렛 보상 젬이 0입니다. 보상 표에 0보다 큰 젬을 입력하세요.");
            }

            if (spec.Weight <= 0)
            {
                throw new InvalidOperationException("룰렛 가중치가 0 이하입니다. 보상 표에 0보다 큰 가중치를 입력하세요.");
            }
        }
    }
}
