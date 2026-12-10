using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// 퀘스트 표가 줄 수, 단계 수, 목표 증가, 보상 양수 규칙을 지키는지 확인하는 테스트.
public class QuestTableTests
{
    private readonly List<QuestTableSO> _tables = new();

    [TearDown]
    public void DestroyTables()
    {
        foreach (QuestTableSO table in _tables)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }

        _tables.Clear();
    }

    [Test]
    public void 줄_3개_단계_5개_목표_증가_보상_양수면_예외가_나지_않는다()
    {
        // 준비: 표준 단계로 줄 3개인 표를 만든다.
        QuestTableSO table = CreateTable(CreateStandardQuestJsons(3));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 줄이_2개면_InvalidOperationException이_난다()
    {
        // 준비: 줄 2개인 표를 만든다.
        QuestTableSO table = CreateTable(CreateStandardQuestJsons(2));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 줄이_4개면_InvalidOperationException이_난다()
    {
        // 준비: 줄 4개인 표를 만든다.
        QuestTableSO table = CreateTable(CreateStandardQuestJsons(4));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 한_줄의_단계가_4개면_InvalidOperationException이_난다()
    {
        // 준비: 둘째 줄의 단계를 4개로 줄인다.
        string[] questJsons = CreateStandardQuestJsons(3);
        string[] stepJsons = QuestTestData.CreateStandardStepJsons();
        questJsons[1] = QuestTestData.CreateQuestJson(QuestType.UpgradePurchase, stepJsons.Take(4).ToArray());
        QuestTableSO table = CreateTable(questJsons);

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 첫_단계_목표가_0이면_InvalidOperationException이_난다()
    {
        // 준비: 첫 줄 첫 단계의 목표를 0으로 바꾼다.
        QuestTableSO table = CreateTableWithFirstQuestStep(0, QuestTestData.CreateStepJson(0d, CurrencyType.Gold, 200d));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 둘째_단계_목표가_첫_단계와_같으면_InvalidOperationException이_난다()
    {
        // 준비: 첫 줄 둘째 단계의 목표를 첫 단계와 같은 50으로 바꾼다.
        QuestTableSO table = CreateTableWithFirstQuestStep(1, QuestTestData.CreateStepJson(50d, CurrencyType.Gold, 500d));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 보상이_0이면_InvalidOperationException이_난다()
    {
        // 준비: 첫 줄 첫 단계의 보상을 0으로 바꾼다.
        QuestTableSO table = CreateTableWithFirstQuestStep(0, QuestTestData.CreateStepJson(50d, CurrencyType.Gold, 0d));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 잘못된 상태라는 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 보상이_음수면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 첫 줄 첫 단계의 보상을 음수로 바꾼다.
        QuestTableSO table = CreateTableWithFirstQuestStep(0, QuestTestData.CreateStepJson(50d, CurrencyType.Gold, -1d));

        // 실행: 검증한다.
        TestDelegate validate = table.Validate;

        // 확인: 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(validate);
    }

    private static string[] CreateStandardQuestJsons(int questCount)
    {
        string[] questJsons = new string[questCount];
        for (int i = 0; i < questCount; i++)
        {
            questJsons[i] = QuestTestData.CreateQuestJson((QuestType)(i % 3), QuestTestData.CreateStandardStepJsons());
        }

        return questJsons;
    }

    private QuestTableSO CreateTableWithFirstQuestStep(int stepIndex, string stepJson)
    {
        string[] questJsons = CreateStandardQuestJsons(3);
        string[] stepJsons = QuestTestData.CreateStandardStepJsons();
        stepJsons[stepIndex] = stepJson;
        questJsons[0] = QuestTestData.CreateQuestJson(QuestType.Click, stepJsons);
        return CreateTable(questJsons);
    }

    private QuestTableSO CreateTable(string[] questJsons)
    {
        QuestTableSO table = ScriptableObject.CreateInstance<QuestTableSO>();
        JsonUtility.FromJsonOverwrite("{\"_quests\":[" + string.Join(",", questJsons) + "]}", table);
        _tables.Add(table);
        return table;
    }
}
