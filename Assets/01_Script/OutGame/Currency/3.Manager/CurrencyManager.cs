using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 재화의 종류를 구분한다.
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
    private RequestQueue _queue;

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
        _queue = PlayerDataManager.Instance.Queue;
        LoadAll();
        PlayerDataManager.Instance.OnPlayerDataChanged += OnPlayerDataChanged;
        _queue.OnQueueChanged += NotifyAll;
    }

    private void OnDestroy()
    {
        if (_queue == null)
        {
            return;
        }

        _queue.OnQueueChanged -= NotifyAll;
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnPlayerDataChanged -= OnPlayerDataChanged;
        }
    }

    public event Action<CurrencyType> OnCurrencyChanged;

    public double Get(CurrencyType type)
    {
        double pending = type == CurrencyType.Gold ? _queue.PendingGold : 0d;
        return _confirmedBalances[(int)type] + pending;
    }

    // 클릭 수입은 화면에 바로 더하고, 서버에는 5초마다 묶어서 보낸다.
    public void AddIncome(double amount, bool isManualClick)
    {
        if (amount <= 0)
        {
            return;
        }

        _queue.RecordIncome(amount, isManualClick);
        OnCurrencyChanged?.Invoke(CurrencyType.Gold);
    }

    private void LoadAll()
    {
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _confirmedBalances[i] = PlayerDataManager.Instance.Data.Get((CurrencyType)i).Amount;
        }
    }

    private void OnPlayerDataChanged()
    {
        LoadAll();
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
