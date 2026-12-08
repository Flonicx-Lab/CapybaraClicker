using System;
using UnityEngine;

// 출석 보상 표를 검사하고 일차별 보상을 알려 준다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        if (_rewardTable == null)
        {
            throw new InvalidOperationException("보상 표가 연결되지 않았습니다. 인스펙터에서 AttendanceRewardTableSO를 연결하세요.");
        }

        _rewardTable.Validate();
    }

    public Currency GetReward(int dayIndex)
    {
        return _rewardTable.Specs[dayIndex].Reward;
    }
}
