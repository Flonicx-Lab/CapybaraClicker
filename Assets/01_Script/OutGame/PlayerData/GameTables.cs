using System;
using UnityEngine;

// 서버가 내려 준 업그레이드, 퀘스트, 룰렛 표와 피버 배율을 검사해 보관한다.
public class GameTables
{
    public UpgradeSpecTableSO Upgrade { get; private set; }
    public QuestTableSO Quest { get; private set; }
    public RouletteRewardTableSO Roulette { get; private set; }
    public double FeverMultiplier { get; private set; }

    public static GameTables Parse(string json)
    {
        Response response = JsonUtility.FromJson<Response>(json);
        var tables = new GameTables
        {
            Upgrade = CreateTable<UpgradeSpecTableSO>(response._upgradeTable),
            Quest = CreateTable<QuestTableSO>(response._questTable),
            Roulette = CreateTable<RouletteRewardTableSO>(response._rouletteTable),
            FeverMultiplier = response._feverMultiplier,
        };
        tables.Quest.Validate();
        tables.Roulette.Validate();
        return tables;
    }

    private static T CreateTable<T>(string json) where T : ScriptableObject
    {
        T table = ScriptableObject.CreateInstance<T>();
        JsonUtility.FromJsonOverwrite(json, table);
        return table;
    }

    [Serializable]
    private class Response
    {
        public string _upgradeTable;
        public string _questTable;
        public string _rouletteTable;
        public double _feverMultiplier;
    }
}
