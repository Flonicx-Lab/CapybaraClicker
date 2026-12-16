using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum CurrencyType
{
    Gold,
    Gem,

    Count
}

// 골드와 젬 재화를 보관하고 변경을 알린다.
public class CurrencyManager : MonoBehaviour
{
    private const string LoginSceneName = "LoginScene";

    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    public static CurrencyManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return; // Destroy는 프레임 끝에 실행되므로 생략하지 않는다
        }

        // 로그인한 이메일이 없으면 저장 키를 만들 수 없으므로 로그인 씬으로 돌려보낸다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다. LoginScene에서 로그인한 뒤 플레이하세요.", this);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        Instance = this;
        _repository = PlayerDataManager.Instance.CurrencyRepository;
        LoadAll();
    }

    public event Action<CurrencyType> OnCurrencyChanged;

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
        _repository.Save(new Currency(type, _balances[(int)type]));
        OnCurrencyChanged?.Invoke(type);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        if (amount <= 0 || _balances[(int)type] < amount)
        {
            return false;
        }

        _balances[(int)type] -= amount;
        _repository.Save(new Currency(type, _balances[(int)type]));
        OnCurrencyChanged?.Invoke(type);
        return true;
    }

    private void LoadAll()
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            var type = (CurrencyType)i;
            _balances[i] = _repository.Load(type).Amount;
        }
    }
}