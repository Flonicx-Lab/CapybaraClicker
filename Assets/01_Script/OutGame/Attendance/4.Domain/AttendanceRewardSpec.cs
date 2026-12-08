using System;
using UnityEngine;

// 출석 보상 한 칸의 정적 기획 값을 보관한다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public Currency Reward => new Currency(_currencyType, _amount);
}
