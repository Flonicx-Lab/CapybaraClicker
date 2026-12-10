using System;
using UnityEngine;

// 퀘스트 한 단계의 목표치와 보상을 보관한다.
[Serializable]
public class QuestStepSpec
{
    [SerializeField] private double _target;
    [SerializeField] private CurrencyType _rewardType;
    [SerializeField] private double _rewardAmount;

    public double Target => _target;
    public Currency Reward => new(_rewardType, _rewardAmount);
}
