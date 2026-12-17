using System;
using UnityEngine;

// 씬의 피버 상태를 보관하고 변경을 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private int _requiredClickCount = 100;
    [SerializeField] private float _duration = 10f; // 초

    private Fever _fever;

    public event Action<IReadOnlyFever> OnFeverChanged;

    public IReadOnlyFever Fever => _fever;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 로그인 없이 연 씬은 다른 매니저가 LoginScene으로 돌려보내므로 배율 없이 만든다.
        GameTables tables = PlayerDataManager.Instance == null ? null : PlayerDataManager.Instance.Tables;
        _fever = new Fever(_requiredClickCount, _duration, tables == null ? 1d : tables.FeverMultiplier);
    }

    private void Update()
    {
        if (!_fever.IsActive)
        {
            return;
        }

        _fever.Tick(Time.deltaTime);
        OnFeverChanged?.Invoke(_fever);
    }

    public void RecordManualClick()
    {
        _fever.RecordManualClick();
        OnFeverChanged?.Invoke(_fever);
    }
}
