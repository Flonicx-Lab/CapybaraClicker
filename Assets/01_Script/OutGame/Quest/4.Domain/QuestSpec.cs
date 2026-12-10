using System;
using System.Collections.Generic;
using UnityEngine;

// 퀘스트 한 줄의 종류, 이름 형식, 단계 목록을 보관한다.
[Serializable]
public class QuestSpec
{
    [SerializeField] private QuestType _type;
    [SerializeField] private string _nameFormat; // {0}에 현재 단계 목표가 들어간다
    [SerializeField] private List<QuestStepSpec> _steps = new();

    public QuestType Type => _type;
    public string NameFormat => _nameFormat;
    public IReadOnlyList<QuestStepSpec> Steps => _steps;
}
