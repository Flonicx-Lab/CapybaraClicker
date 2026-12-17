using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 엔티티들을 보관하고 레벨 변경을 알린다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Dictionary<UpgradeType, Upgrade> _upgradesByType = new();
    private RequestQueue _queue;

    public double ClickPower => CalculatePower(UpgradeType.ClickFlat, UpgradeType.ClickPercent);
    public double AutoPower => CalculatePower(UpgradeType.AutoFlat, UpgradeType.AutoPercent);

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 로그인한 이메일이 없으면 저장 키를 만들 수 없으므로 로그인 씬으로 돌려보낸다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다. LoginScene에서 로그인한 뒤 플레이하세요.", this);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        InitializeUpgrades();
        PlayerDataManager.Instance.OnAvailabilityChanged += OnAvailabilityChanged;
        PlayerDataManager.Instance.OnPlayerDataChanged += OnPlayerDataChanged;
        _queue = PlayerDataManager.Instance.Queue;
        _queue.OnQueueChanged += OnAvailabilityChanged;
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnAvailabilityChanged -= OnAvailabilityChanged;
            PlayerDataManager.Instance.OnPlayerDataChanged -= OnPlayerDataChanged;
        }

        if (_queue != null)
        {
            _queue.OnQueueChanged -= OnAvailabilityChanged;
        }
    }

    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        return GetEntity(type);
    }

    private Upgrade GetEntity(UpgradeType type)
    {
        if (!_upgradesByType.TryGetValue(type, out Upgrade upgrade))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "등록되지 않은 업그레이드 종류입니다.");
        }

        return upgrade;
    }

    private void OnAvailabilityChanged()
    {
        foreach (Upgrade upgrade in _upgradesByType.Values)
        {
            OnUpgradeChanged?.Invoke(upgrade);
        }
    }

    private void OnPlayerDataChanged()
    {
        InitializeUpgrades();
        OnAvailabilityChanged();
    }

    private double CalculatePower(UpgradeType flatType, UpgradeType percentType)
    {
        double flat = 1d + Get(flatType).CurrentEffect;
        double percent = 1d + Get(percentType).CurrentEffect / 100d;
        double allPercent = 1d + Get(UpgradeType.AllPercent).CurrentEffect / 100d;
        return flat * percent * allPercent;
    }

    private void InitializeUpgrades()
    {
        _upgradesByType.Clear();

        foreach (UpgradeSpec spec in PlayerDataManager.Instance.Tables.Upgrade.Specs)
        {
            int savedLevel = Math.Clamp(PlayerDataManager.Instance.Data.Get(spec.Type), 0, spec.MaxLevel);
            var upgrade = new Upgrade(spec, savedLevel);
            if (!_upgradesByType.TryAdd(upgrade.Type, upgrade))
            {
                throw new InvalidOperationException($"업그레이드 테이블에 {upgrade.Type} 종류가 중복되었습니다.");
            }
        }

        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgradesByType.ContainsKey(type))
            {
                throw new InvalidOperationException($"업그레이드 테이블에 {type} 종류가 누락되었습니다.");
            }
        }
    }
}
