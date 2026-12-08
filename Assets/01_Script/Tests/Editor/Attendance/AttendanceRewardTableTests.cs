using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 출석 보상 표의 검사가 잘못된 표를 걸러내는지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string ValidSpec = "{\"_currencyType\":1,\"_amount\":10}";

    [Test]
    public void 일곱_개가_모두_올바르면_통과한다()
    {
        AttendanceRewardTableSO table = CreateTable(Attendance.CycleLength, ValidSpec);

        Assert.DoesNotThrow(table.Validate);
    }

    [TestCase(6)]
    [TestCase(8)]
    public void 일곱_개가_아니면_예외가_난다(int count)
    {
        AttendanceRewardTableSO table = CreateTable(count, ValidSpec);

        Assert.Throws<InvalidOperationException>(table.Validate);
    }

    [Test]
    public void 수량이_0이면_예외가_난다()
    {
        AttendanceRewardTableSO table = CreateTable(Attendance.CycleLength, "{\"_currencyType\":1,\"_amount\":0}");

        Assert.Throws<InvalidOperationException>(table.Validate);
    }

    [TestCase("{\"_currencyType\":1,\"_amount\":-1}")]
    [TestCase("{\"_currencyType\":99,\"_amount\":10}")]
    public void 수량이_음수거나_재화_종류가_없으면_예외가_난다(string spec)
    {
        AttendanceRewardTableSO table = CreateTable(Attendance.CycleLength, spec);

        Assert.Throws<ArgumentOutOfRangeException>(table.Validate);
    }

    private static AttendanceRewardTableSO CreateTable(int count, string spec)
    {
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        string specs = string.Join(",", Enumerable.Repeat(spec, count));
        JsonUtility.FromJsonOverwrite($"{{\"_specs\":[{specs}]}}", table);
        return table;
    }
}
