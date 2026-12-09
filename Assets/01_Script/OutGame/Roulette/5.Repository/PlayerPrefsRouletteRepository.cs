using System;
using System.Globalization;
using UnityEngine;

// PlayerPrefs를 사용해 계정(이메일)마다 룰렛 사용 날짜와 횟수를 따로 저장하고 불러온다.
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string DateFormat = "yyyy-MM-dd";
    private readonly string _dateKey;
    private readonly string _countKey;

    public PlayerPrefsRouletteRepository(string email)
    {
        _dateKey = $"{email}_Roulette_Date";
        _countKey = $"{email}_Roulette_Count";
    }

    public void Save(IReadOnlyRoulette roulette)
    {
        PlayerPrefs.SetString(_dateKey, roulette.LastUsedDate.ToString(DateFormat, CultureInfo.InvariantCulture));
        PlayerPrefs.SetInt(_countKey, roulette.UsedCount);
        PlayerPrefs.Save();
    }

    public Roulette Load()
    {
        string savedDate = PlayerPrefs.GetString(_dateKey, string.Empty);
        DateTime lastUsedDate = DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed)
            ? parsed
            : DateTime.MinValue;
        int usedCount = Math.Clamp(PlayerPrefs.GetInt(_countKey, 0), 0, Roulette.DailyLimit);
        return new Roulette(lastUsedDate, usedCount);
    }
}
