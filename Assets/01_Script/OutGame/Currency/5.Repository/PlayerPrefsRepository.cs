using System.Globalization;
using UnityEngine;

// PlayerPrefs를 사용해 계정(이메일)마다 재화를 따로 저장하고 불러온다.
public class PlayerPrefsRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";
    private readonly string[] _keys;

    public PlayerPrefsRepository(string email)
    {
        _keys = CreateKeys(email);
    }

    public void Save(Currency balance)
    {
        // 클릭마다 디스크 동기 쓰기를 피하기 위해 메모리 반영만 수행하고 종료 시 Unity 자동 저장에 맡긴다.
        PlayerPrefs.SetString(_keys[(int)balance.Type], balance.Amount.ToString("R", CultureInfo.InvariantCulture));
    }

    public Currency Load(CurrencyType type)
    {
        string saved = PlayerPrefs.GetString(_keys[(int)type], string.Empty);
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return new Currency(type, balance);
        }

        return new Currency(type, 0d);
    }

    private static string[] CreateKeys(string email)
    {
        string[] keys = new string[(int)CurrencyType.Count];
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = $"{email}_{KeyPrefix}{(CurrencyType)i}";
        }

        return keys;
    }
}