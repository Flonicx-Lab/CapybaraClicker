using System;
using UnityEngine;

// 골드와 젬 재화를 보관하고 변경을 알린다.
public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    private double _gold;
    private double _gem;

    public event Action OnCurrencyChanged;

    public double Gold => _gold;
    public double Gem => _gem;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return; // Destroy는 프레임 끝에 실행되므로 생략하지 않는다
        }

        Instance = this;
    }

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
