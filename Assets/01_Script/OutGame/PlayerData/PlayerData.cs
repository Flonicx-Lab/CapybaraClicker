using System;
using UnityEngine;

// 서버에 저장할 재화 잔액과 업그레이드 레벨을 직렬화 가능한 배열로 보관한다.
[Serializable]
public class PlayerData
{
    // 열거형의 숫자는 저장 배열의 인덱스이므로 기존 항목의 숫자를 바꾸지 않는다.
    [SerializeField] private double[] _currencies = new double[(int)CurrencyType.Count];
    [SerializeField] private int[] _upgrades = new int[Enum.GetValues(typeof(UpgradeType)).Length];

    public Currency Get(CurrencyType type)
    {
        return new Currency(type, _currencies[(int)type]);
    }

    public int Get(UpgradeType type)
    {
        return _upgrades[(int)type];
    }

    public void Set(Currency balance)
    {
        _currencies[(int)balance.Type] = balance.Amount;
    }

    public void Set(Upgrade upgrade)
    {
        _upgrades[(int)upgrade.Type] = upgrade.Level;
    }

    public void Validate()
    {
        if (_currencies == null || _currencies.Length != (int)CurrencyType.Count ||
            _upgrades == null || _upgrades.Length != Enum.GetValues(typeof(UpgradeType)).Length)
        {
            throw new InvalidOperationException("서버 플레이어 데이터의 재화 또는 업그레이드 항목 수가 맞지 않습니다.");
        }

        for (int i = 0; i < _currencies.Length; i++)
        {
            Get((CurrencyType)i);
        }

        foreach (int level in _upgrades)
        {
            if (level < 0)
            {
                throw new InvalidOperationException("서버 플레이어 데이터에 음수 업그레이드 레벨이 있습니다.");
            }
        }
    }
}
