# 이슈 1. 룰렛을 열어 돌리고 젬 받기

## 시그니처

출석과 같은 계층 폴더(`2.UseCase`, `3.Manager`, `4.Domain`)를 `OutGame/Roulette` 아래에 둔다.

```csharp
// Assets/01_Script/OutGame/Roulette/4.Domain/RouletteRewardSpec.cs
[Serializable]
public class RouletteRewardSpec
{
    [SerializeField] private double _gemAmount;
    [SerializeField] private int _weight;

    public Currency Reward { get; }   // 젬 _gemAmount개
    public int Weight { get; }
}

// Assets/01_Script/OutGame/Roulette/4.Domain/RouletteRewardTableSO.cs
[CreateAssetMenu(menuName = "Roulette/Roulette Reward Table", fileName = "SO_RouletteRewardTable")]
public class RouletteRewardTableSO : ScriptableObject
{
    public const int SlotCount = 6;

    [SerializeField] private List<RouletteRewardSpec> _specs;

    public IReadOnlyList<RouletteRewardSpec> Specs { get; }   // 칸 0~5 순서
    public int TotalWeight { get; }                           // 가중치 합
    public void Validate();
}

// Assets/01_Script/OutGame/Roulette/4.Domain/RouletteDrawer.cs
public static class RouletteDrawer
{
    // roll은 0 이상 TotalWeight 미만이다. 누적 가중치로 칸 번호를 돌려준다.
    public static int Draw(IReadOnlyList<RouletteRewardSpec> specs, double roll);
}

// Assets/01_Script/OutGame/Roulette/3.Manager/RouletteManager.cs
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteRewardTableSO _rewardTable;   // Awake에서 Validate
    public RouletteRewardTableSO RewardTable { get; }
}

// Assets/01_Script/OutGame/Roulette/2.UseCase/SpinRouletteUseCase.cs
public class SpinRouletteUseCase
{
    public int Execute();   // 당첨 칸 번호를 돌려주고 젬을 CurrencyManager.Add로 지급한다
}

// Assets/01_Script/OutGame/UI/UI_Currency.cs (기존 파일에 추가)
public void HoldDisplay(CurrencyType type);      // 이 종류의 숫자 갱신을 멈춘다
public void ReleaseDisplay(CurrencyType type);   // 멈춤을 풀고 현재 값으로 갱신한다
```

- `Validate`: 칸이 6개가 아니면 `InvalidOperationException`, 젬이 0인 칸이나 가중치가 0 이하인 칸이 있으면 `InvalidOperationException`이 난다.
- `Validate`: 젬이 음수면 `Reward`를 만드는 `Currency`가 `ArgumentOutOfRangeException`을 던진다.
- `Draw`: roll이 0보다 작거나 `TotalWeight` 이상이면 `ArgumentOutOfRangeException`이 난다.
- 난수는 `UnityEngine.Random.Range(0, TotalWeight)`(정수 버전)로 만든다. 정수 버전만 최댓값을 포함하지 않아 `Draw`의 범위와 맞다. 실수 버전과 `Random.value`는 최댓값을 포함해서 쓰지 않는다. ([Unity 문서](https://docs.unity3d.com/ScriptReference/Random.Range.html))
- `SpinRouletteUseCase`의 `CanExecute`는 횟수 제한이 생기는 이슈 3에서 더한다.
- `UI_RoulettePopup`과 `UI_RouletteButton`은 공개 멤버가 없는 연결 스크립트다. 팝업이 `UI_Currency`와 `RouletteManager`를 인스펙터로 받고, 회전 시간 3초는 팝업 안 상수다.
- 테스트 파일: `Assets/01_Script/Tests/Editor/Roulette/RouletteRewardTableTests.cs`, `RouletteDrawerTests.cs`.

## 테스트 시나리오

가중치 30, 25, 20, 15, 8, 2인 표를 기준으로 한다. 누적 경계는 30, 55, 75, 90, 98, 100이다.

- [x] [정상] RouletteRewardSpec.Reward — 젬 5개로 만들면 Currency(Gem, 5)다
- [x] [정상] RouletteRewardTableSO.Specs — 칸 6개를 넣으면 넣은 순서대로 6개를 돌려준다
- [x] [정상] RouletteRewardTableSO.TotalWeight — 가중치가 30, 25, 20, 15, 8, 2이면 100이다
- [x] [정상] RouletteRewardTableSO.Validate — 젬 1, 2, 3, 5, 10, 30과 가중치 30, 25, 20, 15, 8, 2인 6칸이면 예외가 나지 않는다
- [x] [경계] RouletteRewardTableSO.Validate — 칸이 5개면 InvalidOperationException이 난다
- [x] [경계] RouletteRewardTableSO.Validate — 칸이 7개면 InvalidOperationException이 난다
- [x] [예외] RouletteRewardTableSO.Validate — 첫 칸의 젬이 0이면 InvalidOperationException이 난다
- [x] [예외] RouletteRewardTableSO.Validate — 마지막 칸의 가중치만 0이면 InvalidOperationException이 난다
- [x] [예외] RouletteRewardTableSO.Validate — 첫 칸의 가중치가 음수면 InvalidOperationException이 난다
- [x] [예외] RouletteRewardTableSO.Validate — 첫 칸의 젬이 음수면 ArgumentOutOfRangeException이 난다
- [x] [경계] RouletteDrawer.Draw — roll이 0이면 칸 0이다
- [x] [경계] RouletteDrawer.Draw — roll이 29.99이면 칸 0이다
- [x] [경계] RouletteDrawer.Draw — roll이 30이면 칸 1이다
- [x] [경계] RouletteDrawer.Draw — roll이 54.99이면 칸 1이다
- [x] [경계] RouletteDrawer.Draw — roll이 55이면 칸 2다
- [x] [경계] RouletteDrawer.Draw — roll이 99.99이면 칸 5다
- [x] [예외] RouletteDrawer.Draw — roll이 음수면 ArgumentOutOfRangeException이 난다
- [x] [예외] RouletteDrawer.Draw — roll이 TotalWeight(100)와 같으면 ArgumentOutOfRangeException이 난다

## Play로 확인

- AC1-4. Given 처음 상태, When 아이콘을 누른다, Then 팝업이 열리고 칸의 Amount와 GemIcon이 표 값으로 채워진다. 게임을 시작할 때 팝업은 열려 있지 않다.
- AC1-5. Given 팝업이 열려 있다, When 돌리기를 누른다, Then 약 3초 뒤에 멈추고, `Pin`이 가리키는 칸의 젬이 지급되며 `MessageText`가 n젬을 받았습니다로 바뀐다.
- AC1-6. Given 회전 중이다, When 정지하기 전이다, Then 상단 젬은 이전 값이고, 정지 후 지급된 값이 된다.
- AC1-7. Given 돌리기를 여러 번 반복한다, When 매번 정지한다, Then 정지한 칸의 젬과 상단 젬 증가량이 같다.
- AC1-8. Given 정지한 뒤이다, When `CloseButton`을 누른다, Then 팝업이 닫힌다.

## 눈으로 판정

- AC1-9. Given 회전 중이다, When 정지에 가까워진다, Then 감속하며 부드럽게 멈추고 끊기거나 갑자기 서지 않는다.
- AC1-10. Given 팝업이 열려 있다, When 칸을 본다, Then 칸의 젬 숫자와 아이콘이 보기 좋게 배치되어 있다.
- AC1-11. Given 한 번 돌린다, When 회전 시간 3초와 `MessageText` 문구(AI가 정한 값)를 본다, Then 사람이 확정하거나 고칠 값을 정한다.
