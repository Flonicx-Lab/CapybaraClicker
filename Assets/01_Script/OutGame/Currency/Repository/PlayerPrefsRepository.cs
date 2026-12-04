using System.Globalization;
using UnityEngine;

// PlayerPrefs를 사용해 재화를 저장하고 불러온다.
public class PlayerPrefsRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";
    private static readonly string[] s_keys = CreateKeys();

    public void Save(CurrencyType type, double balance)
    {
        // 클릭마다 디스크 동기 쓰기를 피하기 위해 메모리 반영만 수행하고 종료 시 Unity 자동 저장에 맡긴다.
        PlayerPrefs.SetString(s_keys[(int)type], balance.ToString("R", CultureInfo.InvariantCulture));
    }

    public double Load(CurrencyType type)
    {
        string saved = PlayerPrefs.GetString(s_keys[(int)type], string.Empty);
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return balance;
        }

        return 0d;
    }

    private static string[] CreateKeys()
    {
        string[] keys = new string[(int)CurrencyType.Count];
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = KeyPrefix + (CurrencyType)i;
        }

        return keys;
    }
}
