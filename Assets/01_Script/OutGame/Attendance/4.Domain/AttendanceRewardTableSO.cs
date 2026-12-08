using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 한 주기의 보상 목록을 보관하는 스크립터블 오브젝트다.
[CreateAssetMenu(menuName = "Attendance/Attendance Reward Table", fileName = "SO_AttendanceRewardTable")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs = new();

    public IReadOnlyList<AttendanceRewardSpec> Specs => _specs;

    public void Validate()
    {
        if (_specs.Count != Attendance.CycleLength)
        {
            throw new InvalidOperationException(
                $"출석 보상이 {_specs.Count}개입니다. 보상 표에 {Attendance.CycleLength}개를 입력하세요.");
        }

        foreach (AttendanceRewardSpec spec in _specs)
        {
            if (spec.Reward.IsZero)
            {
                throw new InvalidOperationException("출석 보상 수량이 0입니다. 보상 표에 0보다 큰 수량을 입력하세요.");
            }
        }
    }
}
