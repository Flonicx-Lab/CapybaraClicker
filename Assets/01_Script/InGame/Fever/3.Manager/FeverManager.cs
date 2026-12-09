using System;
using UnityEngine;

// 씬의 피버 상태를 보관하고 변경을 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private int _requiredClickCount = 100;
    [SerializeField] private float _duration = 10f; // 초
    [SerializeField] private double _activeMultiplier = 2d;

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

        _fever = new Fever(_requiredClickCount, _duration, _activeMultiplier);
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
