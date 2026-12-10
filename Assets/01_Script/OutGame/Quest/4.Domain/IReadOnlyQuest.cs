// 퀘스트 한 줄의 상태를 읽기만 하게 한다.
public interface IReadOnlyQuest
{
    QuestSpec Spec { get; }
    QuestType Type { get; }
    double Progress { get; }
    int ClaimedStepCount { get; }
    bool IsCompleted { get; }
    QuestStepSpec CurrentStep { get; }
    double DisplayProgress { get; }
    bool CanClaim { get; }
}
