using System;
using System.Globalization;
using UnityEngine;

// PlayerPrefs를 사용해 계정(이메일)마다 퀘스트 줄의 진행도와 받은 단계 수를 저장하고 불러온다.
public class PlayerPrefsQuestRepository : IQuestRepository
{
    private readonly string _email;

    public PlayerPrefsQuestRepository(string email)
    {
        _email = email;
    }

    public void Save(IReadOnlyQuest quest)
    {
        // PlayerPrefs에 double이 없어 문자열로 저장한다. float로는 큰 골드 누적값의 정밀도를 잃는다.
        PlayerPrefs.SetString(CreateProgressKey(quest.Type), quest.Progress.ToString("R", CultureInfo.InvariantCulture));
        PlayerPrefs.SetInt(CreateClaimedKey(quest.Type), quest.ClaimedStepCount);
        PlayerPrefs.Save();
    }

    public Quest Load(QuestSpec spec)
    {
        string savedProgress = PlayerPrefs.GetString(CreateProgressKey(spec.Type), string.Empty);
        bool isParsed = double.TryParse(savedProgress, NumberStyles.Float, CultureInfo.InvariantCulture, out double progress);
        if (!isParsed || double.IsNaN(progress) || double.IsInfinity(progress) || progress < 0d)
        {
            progress = 0d;
        }

        int claimedStepCount = Math.Clamp(PlayerPrefs.GetInt(CreateClaimedKey(spec.Type), 0), 0, spec.Steps.Count);
        return new Quest(spec, progress, claimedStepCount);
    }

    private string CreateProgressKey(QuestType type)
    {
        return $"{_email}_Quest_{type}_Progress";
    }

    private string CreateClaimedKey(QuestType type)
    {
        return $"{_email}_Quest_{type}_Claimed";
    }
}
