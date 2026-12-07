using System;
using UnityEngine;

public enum CurrencyType
{
    Gold,
    Gem,

    Count
}

// 골드와 젬 재화를 보관하고 변경을 알린다.
public class CurrencyManager : MonoBehaviour
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    private readonly ICurrencyRepository _repository = new PlayerPrefsRepository();

    public event Action<CurrencyType> OnCurrencyChanged;

    public static CurrencyManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return; // Destroy는 프레임 끝에 실행되므로 생략하지 않는다
        }

        Instance = this;
        LoadAll();
    }

    public double Get(CurrencyType type)
    {
        return _balances[(int)type];
    }

    public void Add(CurrencyType type, double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _balances[(int)type] += amount;
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke(type);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        if (amount <= 0 || _balances[(int)type] < amount)
        {
            return false;
        }

        _balances[(int)type] -= amount;
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke(type);
        return true;
    }

    private void LoadAll()
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            var type = (CurrencyType)i;
            _balances[i] = _repository.Load(type);
        }
    }
}