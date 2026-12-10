using System.Globalization;
using System.Linq;
using UnityEngine;

// 퀘스트 테스트가 함께 쓰는 기획 값을 직렬화 필드 JSON으로 만든다.
public static class QuestTestData
{
    private static readonly double[] s_targets = { 50d, 150d, 400d, 800d, 1500d };
    private static readonly CurrencyType[] s_rewardTypes =
    {
        CurrencyType.Gold, CurrencyType.Gold, CurrencyType.Gem, CurrencyType.Gold, CurrencyType.Gem
    };
    private static readonly double[] s_rewardAmounts = { 200d, 500d, 3d, 2000d, 7d };

    // 확정 스펙의 클릭 줄 값(목표 50~1500, 보상 골드 200 ~ 젬 7)으로 단계 5개를 만든다.
    public static string[] CreateStandardStepJsons()
    {
        return s_targets.Select((target, i) => CreateStepJson(target, s_rewardTypes[i], s_rewardAmounts[i])).ToArray();
    }

    public static string CreateStepJson(double target, CurrencyType rewardType, double rewardAmount)
    {
        return "{\"_target\":" + target.ToString(CultureInfo.InvariantCulture)
            + ",\"_rewardType\":" + (int)rewardType
            + ",\"_rewardAmount\":" + rewardAmount.ToString(CultureInfo.InvariantCulture) + "}";
    }

    public static string CreateQuestJson(QuestType type, string[] stepJsons)
    {
        return "{\"_type\":" + (int)type + ",\"_nameFormat\":\"{0}\",\"_steps\":[" + string.Join(",", stepJsons) + "]}";
    }

    public static QuestSpec CreateSpec(QuestType type)
    {
        return JsonUtility.FromJson<QuestSpec>(CreateQuestJson(type, CreateStandardStepJsons()));
    }
}
