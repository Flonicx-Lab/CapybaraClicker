using System;
using UnityEngine;

// 클릭 파워와 재화를 보관한다.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    // 규칙 1 : 매니저는 UI를 모른다.
    private double _gold;
    private double _gem;

    public event Action OnCurrencyChanged;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _gold += amount;
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGold(double amount)
    {
        if (amount <= 0 || _gold < amount)
        {
            return false;
        }

        _gold -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public void AddGem(double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _gem += amount;
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGem(double amount)
    {
        if (amount <= 0 || _gem < amount)
        {
            return false;
        }

        _gem -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
