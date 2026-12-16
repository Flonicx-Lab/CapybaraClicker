using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 엔티티들을 보관하고 레벨 변경을 알린다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgradesByType = new();
    private IUpgradeRepository _repository;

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

        _repository = PlayerDataManager.Instance.UpgradeRepository;
        InitializeUpgrades();
        PlayerDataManager.Instance.OnAvailabilityChanged += OnAvailabilityChanged;
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnAvailabilityChanged -= OnAvailabilityChanged;
        }
    }

    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        return GetEntity(type);
    }

    public bool TryLevelUp(UpgradeType type)
    {
        Upgrade upgrade = GetEntity(type);
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        _repository.Save(upgrade);
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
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

    private double CalculatePower(UpgradeType flatType, UpgradeType percentType)
    {
        double flat = 1d + Get(flatType).CurrentEffect;
        double percent = 1d + Get(percentType).CurrentEffect / 100d;
        double allPercent = 1d + Get(UpgradeType.AllPercent).CurrentEffect / 100d;
        return flat * percent * allPercent;
    }

    private void InitializeUpgrades()
    {
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        _upgradesByType.Clear();

        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int savedLevel = Math.Clamp(_repository.Load(spec.Type), 0, spec.MaxLevel);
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
