# 이슈 4. 자정 초기화

## 시그니처

```csharp
// Assets/01_Script/OutGame/Quest/4.Domain/QuestDailyReset.cs (새 파일)
// 마지막으로 퀘스트를 초기화한 날짜를 보관하고 하루가 지났는지 판정한다.
public class QuestDailyReset
{
    public QuestDailyReset(DateTime lastResetDate);
    public DateTime LastResetDate { get; }
    public bool IsNewDay(DateTime today);      // today의 날짜가 마지막 날짜보다 뒤인가
    public bool TryAdvance(DateTime today);    // 뒤면 마지막 날짜를 today로 옮기고 true
    public static TimeSpan CalculateTimeUntilReset(DateTime now); // 다음 자정까지 남은 시간
}

// Assets/01_Script/OutGame/Quest/4.Domain/Quest.cs (메서드 추가)
public List<Currency> CloseDay(); // 달성하고 받지 않은 단계를 모두 받고, 진행도 0과 1단계로 돌린다. 받은 보상을 돌려준다

// Assets/01_Script/OutGame/Quest/4.Domain/IQuestRepository.cs (멤버 추가)
void SaveResetDate(DateTime resetDate);
DateTime LoadResetDate(); // 저장값이 없으면 DateTime.MinValue
```

- 저장 키는 `{이메일}_Quest_ResetDate`, 형식은 룰렛과 같은 `yyyy-MM-dd`다.
- 테스트 파일: `QuestDailyResetTests.cs`(새 파일), `QuestTests.cs`, `PlayerPrefsQuestRepositoryTests.cs`.

## 연결 파일 목록

| 파일 | 할 일 |
|---|---|
| `OutGame/Quest/3.Manager/QuestManager.cs` | 시작할 때 초기화 날짜를 불러온다. `IsDayOver`, `CloseDay()`(모든 줄 `CloseDay`, 날짜 이동, 즉시 저장, 변경 알림), 매 프레임 날짜가 지났으면 `OnDayOver` 발행 |
| `OutGame/Quest/2.UseCase/ResetDailyQuestsUseCase.cs` (새 파일) | `CanExecute()`, `Execute()`. 하루를 닫고 받지 않은 보상을 `CurrencyManager.Add`로 지급 |
| `OutGame/UI/UI_QuestButton.cs` | 시작할 때와 `OnDayOver` 때 `ResetDailyQuestsUseCase`를 실행 |
| `OutGame/UI/UI_QuestPopup.cs` | `ResetText`에 "초기화까지 HH:mm:ss"를 초가 바뀔 때마다 표시 |
| 프리팹 `UI_QuestPopup` | `_resetText` 연결 |
| `Docs/구조도.md` | 새 클래스와 연결 |

## AI가 정한 것

- 하루를 닫는 일은 `QuestManager`와 `CurrencyManager`를 묶으므로 `ResetDailyQuestsUseCase`가 한다(ADR-001). 매니저는 UseCase를 부를 수 없어서, 매니저는 날짜가 지났다는 알림(`OnDayOver`)만 내고 항상 화면에 있는 `UI_QuestButton`이 UseCase를 실행한다. 앱을 켤 때 이미 날짜가 지난 경우도 같은 UseCase를 `UI_QuestButton.Start`에서 실행한다.
- 새 계정은 저장된 날짜가 없어 시작할 때 하루를 닫고 오늘 날짜를 저장한다. 받을 단계가 없으므로 지급은 없다.
- 미수령 자동 지급과 초기화는 줄 하나의 규칙이라 `Quest.CloseDay`로 묶어 EditMode로 확인한다.
- AC4-11의 "켜 둔 채 자정이 지남"은 실제 시계를 바꿀 수 없어, Play 중 매니저의 초기화 날짜를 어제로 바꿔 같은 상황을 만든다.

## 테스트 시나리오

- [x] [정상] QuestDailyReset.TryAdvance — 마지막 날짜가 어제면 true이고 마지막 날짜가 오늘이 된다
- [x] [경계] QuestDailyReset.TryAdvance — 마지막 날짜가 오늘이면 false이고 그대로다
- [x] [예외] QuestDailyReset.TryAdvance — 마지막 날짜가 오늘인데 어제로 확인하면 false이고 그대로다
- [x] [경계] QuestDailyReset.IsNewDay — 오늘 23:59:59에 확인하면 false, 다음날 00:00:00이면 true다
- [x] [정상] QuestDailyReset.CalculateTimeUntilReset — 22:30:15이면 1:29:45다
- [x] [경계] QuestDailyReset.CalculateTimeUntilReset — 00:00:00이면 24시간이다
- [x] [정상] Quest.CloseDay — 진행도 67, 수령 단계 1이면 지급 없이 진행도 0, 수령 단계 0이 된다
- [x] [정상] Quest.CloseDay — 진행도 150이고 받지 않았으면 골드 200, 골드 500을 돌려준 뒤 진행도 0, 수령 단계 0이 된다
- [x] [예외] Quest.CloseDay — 두 번 닫으면 두 번째는 빈 목록이다
- [x] [정상] PlayerPrefsQuestRepository.LoadResetDate — 저장값이 없으면 DateTime.MinValue다
- [x] [정상] PlayerPrefsQuestRepository.LoadResetDate — 2026-12-10을 저장하고 불러오면 같은 날짜다

## 완료 조건 대조

| 완료 조건 | 시나리오 |
|---|---|
| AC4-1 | TryAdvance 어제, Quest.CloseDay 67 |
| AC4-2 | TryAdvance 오늘 |
| AC4-3 | TryAdvance 어제로 확인 |
| AC4-4 | Quest.CloseDay 150 |
| AC4-5 | Quest.CloseDay 67 |
| AC4-6 | Quest.CloseDay 두 번 |
| AC4-7 | LoadResetDate 저장과 불러오기, 이슈 1의 진행도 저장 시나리오 |
| AC4-8 | CalculateTimeUntilReset 두 개, IsNewDay 경계 |

## Play로 확인

- [x] AC4-9. Given 팝업이 열린 상태, When 보면, Then `ResetText`가 "초기화까지 HH:mm:ss"로 매초 줄어든다.
  - 18:36:31에 "초기화까지 05:23:28", 4초 뒤 18:36:35에 "초기화까지 05:23:24"였다.
- [x] AC4-10. Given 어제 날짜로 저장된 상태, When 게임을 켜면, Then 진행도와 단계가 초기화되어 있다.
  - Play 밖에서 클릭 진행도 60, 수령 0, 날짜 2026-12-09를 저장하고 로그인했다. 클릭 줄은 진행도 0, 수령 0, "0 / 50"이었고 저장 날짜는 2026-12-10, RedDot은 꺼져 있었다.
  - 골드는 직전 Play 종료 무렵 266에서 480이 되었다. 1단계 200 지급에 자동 수입이 더해진 값으로 보이지만, 시작 전 골드를 따로 재지 않아 정확한 차이는 확인하지 못했다. 지급 자체는 AC4-11에서 정확히 확인했다.
  - 처음에는 같은 Play 안에서 PlayerPrefs를 바꾸고 씬을 다시 불렀는데, 이전 씬의 매니저가 파괴되며 자동 수입으로 쌓인 진행도를 저장해 60을 0으로 덮었다. 그래서 Play를 멈춘 뒤 값을 넣고 다시 켜는 방식으로 확인했다.
- [x] AC4-11. Given 게임을 켜 둔 채 자정이 지남, When 팝업과 `UI_QuestButton`을 보면, Then 진행도, 단계, `RedDot`이 갱신되어 있다.
  - 수동 50회로 클릭 줄이 받기 가능, RedDot 켜짐, 골드 62인 상태에서 매니저의 초기화 날짜를 어제로 바꿨다.
  - 다음 프레임에 골드 266(1단계 200과 자동 수입 4), 진행도 0, 수령 0, 행 "0 / 50", 이름 "50회 클릭하기", RedDot 꺼짐, `IsDayOver` false였다.

## 눈으로 판정

없음. 이 이슈는 시청각 판정 조건이 없다.

## 리팩터링

- 테스트 160개 통과 상태에서 이번 이슈 코드를 다시 봤다. `Quest.CloseDay`는 `ClaimAll` 재사용으로 이미 짧고, 중복이나 긴 메서드가 없어 고치지 않았다.

## 구현 중 정한 것

- 로그인하지 않은 상태에서도 `UI_QuestButton.Start`가 안전하도록 `IsDayOver`는 초기화 날짜가 없으면 false를 돌려준다.
- 팝업의 남은 시간은 매 프레임 문자열을 만들지 않도록 초가 바뀔 때만 고친다. 프리팹의 기존 글자 "초기화까지 00:00:00"과 같은 형식을 쓴다.
