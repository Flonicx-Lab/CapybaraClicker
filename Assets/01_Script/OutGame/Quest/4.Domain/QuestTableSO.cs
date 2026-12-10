using System;
using System.Collections.Generic;
using UnityEngine;

// 퀘스트 줄별 단계 목표와 보상을 보관하는 스크립터블 오브젝트다.
[CreateAssetMenu(menuName = "Quest/Quest Table", fileName = "SO_QuestTable")]
public class QuestTableSO : ScriptableObject
{
    public const int QuestCount = 3;
    public const int StepCount = 5;

    [SerializeField] private List<QuestSpec> _quests = new();

    public IReadOnlyList<QuestSpec> Quests => _quests;

    public void Validate()
    {
        if (_quests.Count != QuestCount)
        {
            throw new InvalidOperationException(
                $"퀘스트 줄이 {_quests.Count}개입니다. 퀘스트 표에 {QuestCount}개를 입력하세요.");
        }

        foreach (QuestSpec quest in _quests)
        {
            ValidateSteps(quest);
        }
    }

    private static void ValidateSteps(QuestSpec quest)
    {
        if (quest.Steps.Count != StepCount)
        {
            throw new InvalidOperationException(
                $"{quest.Type} 줄의 단계가 {quest.Steps.Count}개입니다. 퀘스트 표에 {StepCount}개를 입력하세요.");
        }

        double previousTarget = 0d;
        foreach (QuestStepSpec step in quest.Steps)
        {
            if (step.Target <= previousTarget)
            {
                throw new InvalidOperationException(
                    $"{quest.Type} 줄의 목표 {step.Target}가 앞 단계보다 크지 않습니다. 단계마다 더 큰 목표를 입력하세요.");
            }

            if (step.Reward.IsZero)
            {
                throw new InvalidOperationException($"{quest.Type} 줄의 보상이 0입니다. 0보다 큰 보상을 입력하세요.");
            }

            previousTarget = step.Target;
        }
    }
}
