# 이슈 3. 하루 3회 제한과 저장

## 시그니처

`Upgrade` 선례를 따라 인터페이스는 `4.Domain`에, 구현체는 새 `5.Repository` 폴더에 둔다.

```csharp
// Assets/01_Script/OutGame/Roulette/4.Domain/IReadOnlyRoulette.cs
public interface IReadOnlyRoulette
{
    DateTime LastUsedDate { get; }
    int UsedCount { get; }
    int GetRemaining(DateTime today);
}

// Assets/01_Script/OutGame/Roulette/4.Domain/Roulette.cs
public class Roulette : IReadOnlyRoulette
{
    public const int DailyLimit = 3;
    public Roulette(DateTime lastUsedDate, int usedCount);   // 횟수가 0 미만이거나 3 초과면 ArgumentOutOfRangeException
    public DateTime LastUsedDate { get; }                    // 날짜 부분만 보관
    public int UsedCount { get; }
    public int GetRemaining(DateTime today);                 // DailyLimit - UsedCount
    public bool TryUse(DateTime today);                      // 남으면 UsedCount+1, LastUsedDate=today.Date, true. 없으면 false
}

// Assets/01_Script/OutGame/Roulette/4.Domain/IRouletteRepository.cs
public interface IRouletteRepository
{
    void Save(IReadOnlyRoulette roulette);
    Roulette Load();   // 저장값이 없으면 new Roulette(DateTime.MinValue, 0)
}

// Assets/01_Script/OutGame/Roulette/5.Repository/PlayerPrefsRouletteRepository.cs
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    public PlayerPrefsRouletteRepository(string email);   // 키: {email}_Roulette_Date, {email}_Roulette_Count
}
```

- `GetRemaining`과 `TryUse`는 `today`를 받지만 이슈 4 전까지 날짜로 횟수를 새로 세지 않는다.
- `Save`는 바로 `PlayerPrefs.Save()`를 호출한다. `Load`는 횟수를 0~3으로 맞추고, 날짜가 깨져 있으면 `DateTime.MinValue`로 읽는다.
- `RouletteManager`에 `GetRemaining()`, `TryUse()`, `event Action OnRouletteChanged`를 더한다. 날짜는 `DateTime.Today`를 쓴다.
- `SpinRouletteUseCase`에 `CanExecute()`를 더한다. `Execute`는 차감부터 하고, 실패하면 `InvalidOperationException`을 던진다.
- `UI_RoulettePopup`은 `RemainingText`, 횟수 0 문구와 돌리기 비활성을 처리하고, `UI_RouletteButton`은 `RedDot`을 처리한다.
- 테스트 파일: `Assets/01_Script/Tests/Editor/Roulette/RouletteTests.cs`, `PlayerPrefsRouletteRepositoryTests.cs`.

## 테스트 시나리오

- [x] [정상] Roulette.GetRemaining — 0회 쓴 새 값이면 3이다
- [x] [정상] Roulette.TryUse — 0회 쓴 상태에서 true이고 남은 횟수는 2이다
- [x] [정상] Roulette.TryUse — 시각이 섞인 오늘을 넘기면 LastUsedDate는 날짜 부분이고 UsedCount는 1이다
- [x] [경계] Roulette.TryUse — 2회 쓴 뒤 한 번 더 쓰면 true이고 남은 횟수는 0이다
- [x] [예외] Roulette.TryUse — 3회 쓴 상태면 false이고 UsedCount는 3, 남은 횟수는 0 그대로다
- [x] [경계] Roulette 생성자 — 횟수가 3이면 예외 없이 남은 횟수는 0이다
- [x] [예외] Roulette 생성자 — 횟수가 음수면 ArgumentOutOfRangeException이 난다
- [x] [예외] Roulette 생성자 — 횟수가 4면 ArgumentOutOfRangeException이 난다
- [x] [정상] PlayerPrefsRouletteRepository.Load — 저장값이 없으면 UsedCount는 0이고 남은 횟수는 3이다
- [x] [정상] PlayerPrefsRouletteRepository — 날짜와 횟수를 저장하고 불러오면 같은 값이다
- [x] [경계] PlayerPrefsRouletteRepository — 한 이메일에 저장해도 다른 이메일은 0회다
- [x] [예외] PlayerPrefsRouletteRepository.Load — 횟수가 4로 저장돼 있으면 3으로 읽는다
- [x] [예외] PlayerPrefsRouletteRepository.Load — 날짜 문자열이 깨져 있으면 날짜는 MinValue이다

## EditMode 완료 조건 대응

- AC3-1: Roulette 첫째, Repository Load 첫째
- AC3-2: Roulette TryUse 둘째
- AC3-3: Roulette TryUse 예외

## Play로 확인

- [x] AC3-4. Given 팝업이 열려 있다, When 돌릴 때마다, Then `RemainingText`가 남은 횟수: n/3으로 줄어든다. (3/3 → 2/3 → 1/3 → 0/3)
- [x] AC3-5. Given 3회를 모두 썼다, When 팝업을 본다, Then 돌리기가 비활성이고 `MessageText`가 내일 다시 돌릴 수 있습니다이며 `RedDot`이 꺼져 있다. (interactable false, 문구 일치, RedDot 꺼짐, 4번째 호출은 젬 7 그대로)
- [x] AC3-6. Given 횟수가 남아 있다, When 게임 화면을 본다, Then `RedDot`이 켜져 있고 팝업은 자동으로 열리지 않는다. (RedDot 켜짐, 팝업 꺼짐)
- [x] AC3-7. Given 돌린 직후이다, When 앱을 껐다가 다시 켠다, Then 남은 횟수와 상단 젬이 모두 돌린 뒤 값이다. (씬을 다시 불러온 뒤 0/3, 젬 7. PlayerPrefs 횟수 3, 날짜 2026-12-09. 실제 앱 재시작은 하지 않음)
- [x] AC3-8. Given 다른 이메일로 로그인한다, When 팝업을 연다, Then 그 계정의 횟수가 따로 보인다. (다른 계정은 3/3, 돌리기 활성, RedDot 켜짐)

## 눈으로 판정

없음. 횟수 표시와 저장은 기능이라 AI가 확인한다.
