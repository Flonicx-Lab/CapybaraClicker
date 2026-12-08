// 피버 상태를 외부에서 읽기만 할 수 있도록 제한하는 인터페이스다.
public interface IReadOnlyFever
{
    int ClickCount { get; }
    int RequiredClickCount { get; }
    bool IsGaugeFull { get; }
}
