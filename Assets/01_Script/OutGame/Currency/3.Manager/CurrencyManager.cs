using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum CurrencyType
{
    Gold,
    Gem,

    Count
}

// 서버가 확정한 재화 잔액에 아직 보내지 못한 수입을 더해 보여 주고 변경을 알린다.
public class CurrencyManager : MonoBehaviour
{
    private const string LoginSceneName = "LoginScene";

    private readonly double[] _confirmedBalances = new double[(int)CurrencyType.Count];
    private EconomySync _sync;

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
        _sync = PlayerDataManager.Instance.Sync;
        LoadAll(PlayerDataManager.Instance.CurrencyRepository);
        _sync.OnConfirmed += OnEconomyConfirmed;
        _sync.OnPendingChanged += NotifyAll;
    }

    private void OnDestroy()
    {
        if (_sync == null)
        {
            return;
        }

        _sync.OnConfirmed -= OnEconomyConfirmed;
        _sync.OnPendingChanged -= NotifyAll;
    }

    public event Action<CurrencyType> OnCurrencyChanged;

    public double Get(CurrencyType type)
    {
        return _confirmedBalances[(int)type] + _sync.GetPending(type);
    }

    // 클릭 수입은 화면에 바로 더하고, 서버에는 5초마다 묶어서 보낸다.
    public void AddIncome(double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _sync.RecordIncome(amount);
        OnCurrencyChanged?.Invoke(CurrencyType.Gold);
    }

    // 퀘스트, 출석, 룰렛 보상이 서버 판정으로 옮겨가기 전까지 쓰는 임시 지급이다.
    public void Add(CurrencyType type, double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _sync.RecordCredit(type, amount);
        OnCurrencyChanged?.Invoke(type);
    }

    private void LoadAll(ICurrencyRepository repository)
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            var type = (CurrencyType)i;
            _confirmedBalances[i] = repository.Load(type).Amount;
        }
    }

    private void OnEconomyConfirmed(PlayerData confirmed)
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _confirmedBalances[i] = confirmed.Get((CurrencyType)i).Amount;
        }

        NotifyAll();
    }

    private void NotifyAll()
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            OnCurrencyChanged?.Invoke((CurrencyType)i);
        }
    }
}
