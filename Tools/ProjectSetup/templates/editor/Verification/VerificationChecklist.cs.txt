using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 검증 목록(Docs/Verify/checklist.json)과 판정 결과(Docs/Verify/results.json)를 읽고 쓴다.
// 목록은 AI가 항목을 넣고 빼는 곳이고, 결과는 사령관의 판정을 AI가 읽는 곳이다.
public static class VerificationChecklist
{
    private static readonly string s_folder =
        Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Docs", "Verify");
    private static readonly string s_checklistPath = Path.Combine(s_folder, "checklist.json");
    private static readonly string s_resultsPath = Path.Combine(s_folder, "results.json");

    public static string ChecklistPath => s_checklistPath;

    public static List<VerificationItem> LoadItems()
    {
        if (!File.Exists(s_checklistPath))
        {
            return new List<VerificationItem>();
        }

        return JsonUtility.FromJson<ItemList>(File.ReadAllText(s_checklistPath)).items;
    }

    public static List<VerificationResult> LoadResults()
    {
        if (!File.Exists(s_resultsPath))
        {
            return new List<VerificationResult>();
        }

        return JsonUtility.FromJson<ResultList>(File.ReadAllText(s_resultsPath)).results;
    }

    // 같은 항목의 이전 판정은 새 판정으로 바꾼다.
    public static void SaveResult(List<VerificationResult> results, VerificationResult result)
    {
        results.RemoveAll(existing => existing.id == result.id);
        results.Add(result);
        Directory.CreateDirectory(s_folder);
        File.WriteAllText(s_resultsPath, JsonUtility.ToJson(new ResultList { results = results }, true));
    }

    // JsonUtility가 JSON 키와 같은 이름의 공개 필드로 읽는다.
    [Serializable]
    private sealed class ItemList
    {
        public List<VerificationItem> items = new();
    }

    [Serializable]
    private sealed class ResultList
    {
        public List<VerificationResult> results = new();
    }
}
