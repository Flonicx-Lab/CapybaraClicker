using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 엔티티들을 보관하고 레벨 변경을 알린다.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;
    private readonly IUpgradeRepository _repository = new PlayerPrefsUpgradeRepository();

    private readonly Dictionary<UpgradeType, Upgrade> _upgradesByType = new();

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        InitializeUpgrades();
    }

    public event Action<UpgradeType> OnUpgradeChanged;

    public Upgrade Get(UpgradeType type)
    {
        if (!_upgradesByType.TryGetValue(type, out Upgrade upgrade))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "등록되지 않은 업그레이드 종류입니다.");
        }

        return upgrade;
    }

    public bool TryLevelUp(UpgradeType type)
    {
        Upgrade upgrade = Get(type);
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        _repository.Save(type, upgrade.Level);
        OnUpgradeChanged?.Invoke(type);
        return true;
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