using System;
using UnityEngine;

// 씬의 피버 상태를 보관하고 변경을 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private int _requiredClickCount = 100;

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

        _fever = new Fever(_requiredClickCount);
    }

    public void RecordManualClick()
    {
        _fever.RecordManualClick();
        OnFeverChanged?.Invoke(_fever);
    }
}
