using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 일차별 보상 목록을 보관하는 스크립터블 오브젝트다.
[CreateAssetMenu(menuName = "Attendance/Attendance Reward Table", fileName = "SO_AttendanceRewardTable")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs = new();

    public IReadOnlyList<AttendanceRewardSpec> Specs => _specs;

    public void Validate()
    {
        if (_specs.Count != Attendance.CycleLength)
        {
            throw new InvalidOperationException($"출석 보상 표는 {Attendance.CycleLength}일치를 채워야 합니다.");
        }

        for (int i = 0; i < _specs.Count; i++)
        {
            // 재화 종류가 없거나 수량이 음수면 Currency를 만들 때 예외가 난다.
            if (_specs[i].Reward.IsZero)
            {
                throw new InvalidOperationException($"출석 보상 표의 {i + 1}일차 수량은 0보다 커야 합니다.");
            }
        }
    }
}
