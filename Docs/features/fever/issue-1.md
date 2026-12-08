# 이슈 1. 클릭하면 게이지가 찬다

## 시그니처

기존 아웃게임과 같은 계층 폴더(`4.Domain`, `3.Manager`)를 `InGame/Fever` 아래에 둔다.

```csharp
// Assets/01_Script/InGame/Fever/4.Domain/IReadOnlyFever.cs
public interface IReadOnlyFever
{
    int ClickCount { get; }
    int RequiredClickCount { get; }
    bool IsGaugeFull { get; }
}

// Assets/01_Script/InGame/Fever/4.Domain/Fever.cs
public class Fever : IReadOnlyFever
{
    public Fever(int requiredClickCount);
    public int ClickCount { get; }
    public int RequiredClickCount { get; }
    public bool IsGaugeFull { get; }
    public void RecordManualClick();
}

// Assets/01_Script/InGame/Fever/3.Manager/FeverManager.cs
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private int _requiredClickCount = 100;

    public event Action<IReadOnlyFever> OnFeverChanged;
    public IReadOnlyFever Fever { get; }
    public void RecordManualClick();
}
```

- `new Fever(requiredClickCount)`: 1보다 작으면 `ArgumentOutOfRangeException`.
- `RecordManualClick`: 게이지가 가득 찬 뒤에는 아무것도 바뀌지 않는다.
- `Capybara.Hit`은 직접 클릭일 때만 `FeverManager.RecordManualClick`을 부른다.
- `Assets/01_Script/OutGame/UI/UI_Fever.cs`는 `OnFeverChanged`를 구독해 막대를 채운다. 공개 멤버는 없다.

## 테스트 시나리오

- [x] [정상] Fever 생성 — 100을 넘기면 ClickCount는 0, RequiredClickCount는 100, IsGaugeFull은 false다
- [x] [정상] RecordManualClick — 처음 상태에서 한 번 부르면 ClickCount는 1이다
- [x] [경계] RecordManualClick — 99번 부르면 ClickCount는 99이고 IsGaugeFull은 false다
- [x] [경계] RecordManualClick — 100번째를 부르면 ClickCount는 100이고 IsGaugeFull은 true다
- [x] [경계] RecordManualClick — 가득 찬 뒤 더 불러도 ClickCount는 100이고 IsGaugeFull은 true다
- [x] [경계] Fever 생성 — 1을 넘기면 한 번 클릭으로 가득 찬다
- [x] [예외] Fever 생성 — 0을 넘기면 ArgumentOutOfRangeException이 난다
- [x] [예외] Fever 생성 — 음수를 넘기면 ArgumentOutOfRangeException이 난다

## Play로 확인

- AC1-5. Given 평소, When 카피바라를 직접 클릭, Then 막대가 차오른다.
- AC1-6. Given 평소, When 자동 클릭만 일어남, Then 막대가 차지 않는다.
- AC1-7. Given 평소, When 팝업이나 HUD 위를 클릭, Then 막대가 차지 않는다.
- AC1-8. Given 게이지를 모은 상태, When 게임을 다시 켬, Then 막대가 0이다.
