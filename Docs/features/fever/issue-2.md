# 이슈 2. 가득 차면 피버가 터진다

## 시그니처

```csharp
// Assets/01_Script/InGame/Fever/4.Domain/IReadOnlyFever.cs
public interface IReadOnlyFever
{
    int ClickCount { get; }
    int RequiredClickCount { get; }
    bool IsActive { get; }
    float Duration { get; }
    float RemainingTime { get; }
    double DamageMultiplier { get; }
}

// Assets/01_Script/InGame/Fever/4.Domain/Fever.cs
public class Fever : IReadOnlyFever
{
    public Fever(int requiredClickCount, float duration, double activeMultiplier);
    public void RecordManualClick();
    public void Tick(float deltaTime);
}
```

- `IsGaugeFull`은 `IsActive`로 합친다. 가득 차는 순간 발동하므로 두 값이 항상 같다.
- 생성자: `requiredClickCount`가 1 미만, `duration`이 0 이하, `activeMultiplier`가 1 미만이면 `ArgumentOutOfRangeException`.
- `RecordManualClick`: 필요 횟수에 닿으면 발동하고 `RemainingTime`을 `Duration`으로 한다. 피버 중에는 아무것도 바뀌지 않는다.
- `Tick`: 피버 중에만 남은 시간을 줄인다. 0에 닿으면 피버를 끝내고 `ClickCount`를 0으로 한다.
- `DamageMultiplier`: 평소 1, 피버 중 `activeMultiplier`.
- `FeverManager`: 새 공개 멤버 없음. `_duration = 10`, `_activeMultiplier = 2`를 인스펙터에 더하고 피버 중에 `Tick`을 부른다.
- `Capybara.Hit`: 배율을 곱한 뒤 직접 클릭을 기록한다.
- `UI_Fever`: 막대, 막대 색, 이펙트, 아이콘을 표시한다.

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`

## 테스트 시나리오

- [x] [정상] Fever 생성 — 처음에는 IsActive가 false이고 DamageMultiplier는 1이다
- [x] [경계] RecordManualClick — 100번째를 부르면 IsActive가 true, DamageMultiplier는 2, RemainingTime은 10이다
- [x] [정상] Tick — 피버 중 9초가 흐르면 RemainingTime은 1이고 피버가 유지된다
- [x] [경계] Tick — 피버 중 10초가 흐르면 IsActive가 false, DamageMultiplier는 1, ClickCount는 0, RemainingTime은 0이다
- [x] [정상] Tick — 피버가 아닐 때 부르면 아무것도 바뀌지 않는다
- [x] [경계] RecordManualClick — 피버 중에 부르면 ClickCount와 RemainingTime이 바뀌지 않는다
- [x] [경계] RecordManualClick — 피버가 끝난 뒤 100번 부르면 다시 발동한다
- [x] [예외] Fever 생성 — duration이 0이면 ArgumentOutOfRangeException이 난다
- [x] [예외] Fever 생성 — activeMultiplier가 1보다 작으면 ArgumentOutOfRangeException이 난다

## Play로 확인

- AC2-6. Given 99번 클릭한 상태, When 100번째 클릭, Then 그 클릭은 평소 데미지이고 피버가 켜진다.
- AC2-7. Given 피버 중, When 직접 클릭과 자동 클릭, Then 데미지 숫자와 얻는 골드가 평소의 두 배다.
- AC2-8. Given 피버 중, When 10초가 흐름, Then 막대가 일정한 속도로 줄어 0이 되고 데미지가 평소로 돌아온다.
- AC2-9. Given 평소, When 피버가 켜짐, Then 카피바라 뒤에 빛과 반짝임이 켜지고, 막대 색이 바뀌고, 데미지 아이콘이 막대 옆에 보인다.
- AC2-10. Given 피버 중, When 피버가 끝남, Then 화면이 평소 모습으로 돌아온다.
- AC2-11. Given 피버 중, When 카피바라를 클릭, Then 이펙트가 클릭을 막지 않는다.
