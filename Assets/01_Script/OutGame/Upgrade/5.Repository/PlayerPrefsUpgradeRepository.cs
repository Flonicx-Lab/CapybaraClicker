using System;
using UnityEngine;

// PlayerPrefs를 사용해 계정(이메일)마다 업그레이드 레벨을 따로 저장하고 불러온다.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";
    private readonly string[] _keys;

    public PlayerPrefsUpgradeRepository(string email)
    {
        _keys = CreateKeys(email);
    }

    public void Save(Upgrade upgrade)
    {
        PlayerPrefs.SetInt(_keys[(int)upgrade.Type], upgrade.Level);
    }

    public int Load(UpgradeType type)
    {
        return PlayerPrefs.GetInt(_keys[(int)type], 0);
    }

    private static string[] CreateKeys(string email)
    {
        Array values = Enum.GetValues(typeof(UpgradeType));
        string[] keys = new string[values.Length];
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = $"{email}_{KeyPrefix}{(UpgradeType)values.GetValue(i)}";
        }

        return keys;
    }
}
