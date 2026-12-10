using System;

public interface IQuestRepository
{
    void Save(IReadOnlyQuest quest);
    Quest Load(QuestSpec spec);
    void SaveResetDate(DateTime resetDate);
    DateTime LoadResetDate();
}
