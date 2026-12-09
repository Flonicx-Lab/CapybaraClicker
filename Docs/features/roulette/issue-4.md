# 이슈 4. 자정 복구

## 시그니처

```csharp
// Roulette.cs (기존 파일 수정, 시그니처는 그대로)
public int GetRemaining(DateTime today);   // today가 마지막 사용일보다 뒤면 3. 같거나 앞이면 3 - UsedCount
public bool TryUse(DateTime today);        // today가 마지막 사용일보다 뒤면 횟수를 0으로 새로 센 뒤 쓴다. 쓰면 LastUsedDate는 기존과 today 중 더 늦은 날짜

// Assets/01_Script/OutGame/Roulette/4.Domain/DayChangeDetector.cs (신규)
public class DayChangeDetector
{
    public DayChangeDetector(DateTime today);
    public bool TryDetectChange(DateTime today);   // 날짜 부분이 직전과 다르면 true를 한 번 돌려주고 기준을 갱신한다
}
```

- 날짜를 과거로 돌려도 횟수는 늘지 않는다. 과거 날짜로 써도 `LastUsedDate`가 뒤로 가지 않아서, 날짜를 다시 돌려 횟수를 되돌리는 악용이 막힌다.
- 미래로 넘기는 조작은 막지 않는다(확정 스펙).
- 테스트 파일: `Assets/01_Script/Tests/Editor/Roulette/RouletteTests.cs`에 추가하고 `DayChangeDetectorTests.cs`를 새로 만든다.

## 연결 파일 목록

- `RouletteManager`: `Update`에서 `DayChangeDetector`로 날짜 변화를 감지해 `OnRouletteChanged`를 발행한다.
- `UI_RoulettePopup`: `OnEnable`에서 `OnRouletteChanged`를 구독하고 `OnDisable`에서 해제한다. 회전 중이면 갱신하지 않고 `FinishSpin`에서 갱신한다.
- `UI_RouletteButton`: 이미 이벤트를 구독하므로 수정하지 않는다.
- 씬과 프리팹 수정은 없다.

## 테스트 시나리오

- [x] [정상] Roulette.GetRemaining — 어제 3회 썼고 오늘 확인하면 3이다
- [x] [정상] Roulette.TryUse — 어제 3회 쓴 상태에서 오늘 쓰면 true이고 UsedCount는 1, LastUsedDate는 오늘이다
- [x] [경계] Roulette.GetRemaining — 오늘 1회 썼고 어제 날짜로 확인하면 2 그대로다
- [x] [정상] Roulette.GetRemaining — 오늘 3회 썼고 내일 날짜로 확인하면 3이다
- [x] [경계] Roulette.GetRemaining — 마지막 사용일이 내일이고 3회 썼을 때 오늘 확인하면 0 그대로다
- [x] [경계] Roulette.GetRemaining — 오늘 3회 썼고 내일 00:00:01로 확인하면 3, 오늘 23:59:59로 확인하면 0이다
- [x] [예외] Roulette.TryUse — 오늘 3회 쓴 뒤 어제 날짜로 쓰려 하면 false이다
- [x] [경계] Roulette.TryUse — 오늘 1회 쓴 상태에서 어제 날짜로 쓰면 true이고 LastUsedDate는 오늘 그대로, UsedCount는 2이다
- [x] [정상] DayChangeDetector.TryDetectChange — 같은 날짜로 부르면 false이다
- [x] [정상] DayChangeDetector.TryDetectChange — 다음 날로 부르면 true이고, 같은 날로 다시 부르면 false이다
- [x] [경계] DayChangeDetector.TryDetectChange — 같은 날짜에서 시각만 다르면 false이다
- [x] [경계] DayChangeDetector.TryDetectChange — 날짜가 과거로 바뀌어도 true이다

## EditMode 완료 조건 대응

- AC4-1: Roulette 첫째
- AC4-2: Roulette 셋째
- AC4-3: Roulette 넷째
- AC4-4: Roulette 다섯째
- AC4-6: Roulette 일곱째, 여덟째

## Play로 확인

- [x] AC4-5. Given 게임을 켜 둔 채 3회를 모두 썼다, When 자정이 지난다, Then `RedDot`이 켜지고 열려 있는 팝업의 `RemainingText`가 3/3으로 바뀐다. 회전 중이면 정지 후 바뀐다. (소진 직후 RedDot 꺼짐, 0/3, 돌리기 비활성 → 날짜 변경 후 RedDot 켜짐, 3/3, 돌리기 활성, 문구 "룰렛을 돌려 보세요." 회전 중 변경 시 2/3 유지 → 정지 후 3/3)
- [x] AC4-6. Given 3회를 쓴 뒤 기기 날짜를 과거로 돌렸다, When 게임을 다시 켠다, Then 횟수는 늘지 않는다. (저장된 날짜를 미래로 넣고 다시 불러와 확인한다) (날짜 오늘+5, 횟수 3을 저장하고 GameScene 재로드 → 남은 횟수 0, 돌리기 불가)

시스템 날짜를 실제로 바꿀 수 없어서 AC4-5는 `RouletteManager`의 비공개 필드를 `eval`로 어제로 바꾸는 방식으로 확인한다. 통하지 않으면 확인하지 못한 것으로 적는다.

## 눈으로 판정

없음. 자정 갱신은 기능이라 AI가 확인한다.
