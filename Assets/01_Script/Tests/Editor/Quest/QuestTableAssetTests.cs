using System.Linq;
using NUnit.Framework;
using UnityEditor;

// 실제 퀘스트 표 에셋의 보상 수준이 확정 스펙의 기준을 지키는지 확인하는 테스트.
public class QuestTableAssetTests
{
    private const string TablePath = "Assets/07_Data/SO_QuestTable.asset";
    private const double DailyGemTotal = 30d;
    private const double RouletteDailyGemExpectation = 10.7d; // 룰렛 스펙의 하루 기대 젬

    private QuestTableSO _table;

    [SetUp]
    public void LoadTable()
    {
        _table = AssetDatabase.LoadAssetAtPath<QuestTableSO>(TablePath);
    }

    [Test]
    public void 에셋이_검사를_통과한다()
    {
        // 준비: 실제 에셋을 불러온다.
        QuestTableSO table = _table;

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(validate);
    }

    [TestCase(QuestType.Click, new[] { 50d, 150d, 400d, 800d, 1500d })]
    [TestCase(QuestType.UpgradePurchase, new[] { 3d, 8d, 15d, 25d, 40d })]
    [TestCase(QuestType.GoldEarned, new[] { 500d, 2000d, 10000d, 50000d, 200000d })]
    public void 줄별_목표가_확정_스펙_표와_같다(QuestType type, double[] expectedTargets)
    {
        // 준비: 그 종류의 줄을 찾는다.
        QuestSpec quest = _table.Quests.First(spec => spec.Type == type);

        // 실행: 단계 목표를 순서대로 읽는다.
        double[] targets = quest.Steps.Select(step => step.Target).ToArray();

        // 확인: 확정 스펙 표와 같아야 한다.
        Assert.That(targets, Is.EqualTo(expectedTargets));
    }

    [Test]
    public void 모든_줄의_젬_합은_30이고_룰렛_하루_기대값보다_크다()
    {
        // 준비: 모든 줄의 단계를 모은다.
        QuestStepSpec[] steps = _table.Quests.SelectMany(quest => quest.Steps).ToArray();

        // 실행: 젬 보상을 더한다.
        double gemTotal = steps.Where(step => step.Reward.Type == CurrencyType.Gem).Sum(step => step.Reward.Amount);

        // 확인: 30이고 룰렛 하루 기대값보다 커야 한다.
        Assert.That(gemTotal, Is.EqualTo(DailyGemTotal));
        Assert.That(gemTotal, Is.GreaterThan(RouletteDailyGemExpectation));
    }

    [Test]
    public void 같은_재화끼리는_높은_단계_보상이_낮은_단계보다_크다()
    {
        foreach (QuestSpec quest in _table.Quests)
        {
            // 준비: 한 줄의 단계를 재화별로 나눈다.
            foreach (CurrencyType type in new[] { CurrencyType.Gold, CurrencyType.Gem })
            {
                // 실행: 그 재화의 보상을 단계 순서대로 읽는다.
                double[] amounts = quest.Steps.Where(step => step.Reward.Type == type)
                    .Select(step => step.Reward.Amount).ToArray();

                // 확인: 앞 단계보다 커야 한다.
                for (int i = 1; i < amounts.Length; i++)
                {
                    Assert.That(amounts[i], Is.GreaterThan(amounts[i - 1]), $"{quest.Type} 줄 {type} 보상");
                }
            }
        }
    }
}
