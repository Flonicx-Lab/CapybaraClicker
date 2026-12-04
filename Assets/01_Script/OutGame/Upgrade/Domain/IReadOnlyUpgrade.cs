// 업그레이드 상태를 외부에서 읽기만 할 수 있도록 제한하는 인터페이스다.
public interface IReadOnlyUpgrade
{
    UpgradeSpec Spec { get; }
    UpgradeType Type { get; }
    int Level { get; }
    bool IsMaxLevel { get; }
    double CurrentEffect { get; }
    Currency CurrentCost { get; }
}
