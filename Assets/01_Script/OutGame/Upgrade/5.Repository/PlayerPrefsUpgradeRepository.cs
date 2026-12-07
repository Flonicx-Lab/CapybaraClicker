using System;
using UnityEngine;

// PlayerPrefs를 사용해 업그레이드 레벨을 저장하고 불러온다.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";
    private static readonly string[] s_keys = CreateKeys();

    public void Save(UpgradeType type, int level)
    {
        PlayerPrefs.SetInt(s_keys[(int)type], level);
    }

    public int Load(UpgradeType type)
    {
        return PlayerPrefs.GetInt(s_keys[(int)type], 0);
    }

    private static string[] CreateKeys()
    {
        Array values = Enum.GetValues(typeof(UpgradeType));
        string[] keys = new string[values.Length];
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = KeyPrefix + (UpgradeType)values.GetValue(i);
        }

        return keys;
    }
}
