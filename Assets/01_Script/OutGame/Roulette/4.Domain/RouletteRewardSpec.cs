using System;
using UnityEngine;

// 룰렛 한 칸의 젬 수량과 가중치를 보관한다.
[Serializable]
public class RouletteRewardSpec
{
    [SerializeField] private double _gemAmount;
    [SerializeField] private int _weight;

    public Currency Reward => new Currency(CurrencyType.Gem, _gemAmount);

    public int Weight => _weight;
}
