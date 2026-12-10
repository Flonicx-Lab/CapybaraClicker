public interface IQuestRepository
{
    void Save(IReadOnlyQuest quest);
    Quest Load(QuestSpec spec);
}
