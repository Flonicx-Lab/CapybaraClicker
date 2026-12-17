using System;
using System.Globalization;
using UnityEngine;

// 서버가 확정한 재화, 업그레이드, 수령 기록을 직렬화 가능한 배열로 보관한다.
[Serializable]
public class PlayerData
{
    // 열거형의 숫자는 저장 배열의 인덱스이므로 기존 항목의 숫자를 바꾸지 않는다.
    [SerializeField] private double[] _currencies = new double[(int)CurrencyType.Count];
    [SerializeField] private int[] _upgrades = new int[Enum.GetValues(typeof(UpgradeType)).Length];
    [SerializeField] private double[] _questProgress = new double[QuestTableSO.QuestCount];
    [SerializeField] private int[] _questClaimedSteps = new int[QuestTableSO.QuestCount];
    [SerializeField] private string _questResetDate = "0001-01-01";
    [SerializeField] private string _attendanceDate = "0001-01-01";
    [SerializeField] private int _attendanceCount;
    [SerializeField] private string _rouletteDate = "0001-01-01";
    [SerializeField] private int _rouletteCount;

    public DateTime QuestResetDate => ParseDate(_questResetDate);

    public Currency Get(CurrencyType type)
    {
        return new Currency(type, _currencies[(int)type]);
    }

    public int Get(UpgradeType type)
    {
        return _upgrades[(int)type];
    }

    public Quest GetQuest(QuestSpec spec)
    {
        return new Quest(spec, _questProgress[(int)spec.Type], _questClaimedSteps[(int)spec.Type]);
    }

    public int GetClaimedStepCount(QuestType type)
    {
        return _questClaimedSteps[(int)type];
    }

    public Attendance GetAttendance()
    {
        return new Attendance(ParseDate(_attendanceDate), _attendanceCount);
    }

    public Roulette GetRoulette()
    {
        return new Roulette(ParseDate(_rouletteDate), _rouletteCount);
    }

    public double GetQuestProgress(QuestType type)
    {
        return _questProgress[(int)type];
    }

    public void Validate()
    {
        if (_currencies == null || _currencies.Length != (int)CurrencyType.Count ||
            _upgrades == null || _upgrades.Length != Enum.GetValues(typeof(UpgradeType)).Length)
        {
            throw new InvalidOperationException("서버 플레이어 데이터의 재화 또는 업그레이드 항목 수가 맞지 않습니다.");
        }

        for (int i = 0; i < _currencies.Length; i++)
        {
            Get((CurrencyType)i);
        }

        foreach (int level in _upgrades)
        {
            if (level < 0)
            {
                throw new InvalidOperationException("서버 플레이어 데이터에 음수 업그레이드 레벨이 있습니다.");
            }
        }

        ValidateProgress();
        GetAttendance();
        GetRoulette();
        ParseDate(_questResetDate);
    }

    private void ValidateProgress()
    {
        if (_questProgress == null || _questClaimedSteps == null ||
            _questProgress.Length != QuestTableSO.QuestCount || _questClaimedSteps.Length != QuestTableSO.QuestCount)
        {
            throw new InvalidOperationException("서버 퀘스트 항목 수가 맞지 않습니다.");
        }

        for (int i = 0; i < _questProgress.Length; i++)
        {
            if (double.IsNaN(_questProgress[i]) || double.IsInfinity(_questProgress[i]) || _questProgress[i] < 0d ||
                _questClaimedSteps[i] < 0 || _questClaimedSteps[i] > QuestTableSO.StepCount)
            {
                throw new InvalidOperationException("서버 퀘스트 진행도나 수령 기록이 올바르지 않습니다.");
            }
        }
    }

    private static DateTime ParseDate(string date)
    {
        return DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
