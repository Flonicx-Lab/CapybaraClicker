# 이슈 1. 클릭 줄 진행과 개별 수령

## 시그니처

룰렛과 같은 계층 폴더(`2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`)를 `OutGame/Quest` 아래에 둔다.

```csharp
// Assets/01_Script/OutGame/Quest/4.Domain/QuestType.cs
public enum QuestType
{
    Click,
    UpgradePurchase,
    GoldEarned
}

// Assets/01_Script/OutGame/Quest/4.Domain/QuestStepSpec.cs
[Serializable]
public class QuestStepSpec
{
    [SerializeField] private double _target;
    [SerializeField] private CurrencyType _rewardType;
    [SerializeField] private double _rewardAmount;

    public double Target { get; }
    public Currency Reward { get; }
}

// Assets/01_Script/OutGame/Quest/4.Domain/QuestSpec.cs
[Serializable]
public class QuestSpec
{
    [SerializeField] private QuestType _type;
    [SerializeField] private string _nameFormat; // {0}에 현재 단계 목표가 들어간다
    [SerializeField] private List<QuestStepSpec> _steps;

    public QuestType Type { get; }
    public string NameFormat { get; }
    public IReadOnlyList<QuestStepSpec> Steps { get; }
}

// Assets/01_Script/OutGame/Quest/4.Domain/QuestTableSO.cs
[CreateAssetMenu(menuName = "Quest/Quest Table", fileName = "SO_QuestTable")]
public class QuestTableSO : ScriptableObject
{
    public const int QuestCount = 3;
    public const int StepCount = 5;

    [SerializeField] private List<QuestSpec> _quests;

    public IReadOnlyList<QuestSpec> Quests { get; }
    public void Validate();
}

// Assets/01_Script/OutGame/Quest/4.Domain/IReadOnlyQuest.cs
public interface IReadOnlyQuest
{
    QuestSpec Spec { get; }
    QuestType Type { get; }
    double Progress { get; }          // 하루 누적값
    int ClaimedStepCount { get; }
    QuestStepSpec CurrentStep { get; } // 모두 받았으면 마지막 단계
    double DisplayProgress { get; }    // 현재 목표를 넘지 않는 진행도
    bool CanClaim { get; }
}

// Assets/01_Script/OutGame/Quest/4.Domain/Quest.cs
public class Quest : IReadOnlyQuest
{
    public Quest(QuestSpec spec, double progress = 0d, int claimedStepCount = 0);
    public void AddProgress(double amount);
    public bool TryClaim(out Currency reward);
}

// Assets/01_Script/OutGame/Quest/4.Domain/IQuestRepository.cs
public interface IQuestRepository
{
    void Save(IReadOnlyQuest quest);
    Quest Load(QuestSpec spec);
}

// Assets/01_Script/OutGame/Quest/5.Repository/PlayerPrefsQuestRepository.cs
public class PlayerPrefsQuestRepository : IQuestRepository
{
    public PlayerPrefsQuestRepository(string email);
}
```

- `QuestTableSO.Validate`: 줄이 3개가 아니거나, 한 줄의 단계가 5개가 아니거나, 목표가 0 이하이거나 앞 단계보다 크지 않거나, 보상이 0이면 `InvalidOperationException`이 난다.
- `QuestTableSO.Validate`: 보상이 음수면 `Reward`를 만드는 `Currency`가 `ArgumentOutOfRangeException`을 던진다.
- `Quest` 생성자: `spec`이 null이면 `ArgumentNullException`, 진행도가 음수나 유한하지 않은 수면 `ArgumentOutOfRangeException`, 수령 단계가 0보다 작거나 단계 수보다 크면 `ArgumentOutOfRangeException`이 난다.
- `AddProgress`: 음수나 유한하지 않은 수면 `ArgumentOutOfRangeException`이 난다.
- `TryClaim`: 받을 수 없으면 `false`와 `default` 보상을 돌려주고 상태를 바꾸지 않는다.
- `Load`: 저장값이 없으면 진행도 0, 수령 단계 0이다. 수령 단계 저장값이 범위를 벗어나면 0과 단계 수 사이로 맞춘다.
- 테스트 파일: `Assets/01_Script/Tests/Editor/Quest/QuestTableTests.cs`, `QuestTests.cs`, `PlayerPrefsQuestRepositoryTests.cs`.

## 연결 파일 목록

| 파일 | 할 일 |
|---|---|
| `OutGame/Quest/3.Manager/QuestManager.cs` (새 파일) | 표를 검사하고 줄 3개를 보관한다. `Record(종류, 양)`, `TryClaim(종류, out 보상)`, `Get(종류)`, `OnQuestChanged`. 진행도는 최대 5초 지연 저장, 수령은 즉시 저장, 일시정지와 종료 때 저장 |
| `OutGame/Quest/2.UseCase/ClaimQuestUseCase.cs` (새 파일) | `CanExecute(종류)`, `Execute(종류)`. 수령하고 `CurrencyManager.Add`로 지급 |
| `OutGame/UI/UI_QuestButton.cs` (새 파일) | 누르면 퀘스트창을 연다 |
| `OutGame/UI/UI_QuestPopup.cs` (새 파일) | 닫기 버튼 |
| `OutGame/UI/UI_QuestItem.cs` (새 파일) | 인스펙터의 `QuestType` 줄 하나를 표시하고 수령 입력을 전달한다. 상태별 스프라이트 교체 |
| `InGame/Capybara/Capybara.cs` (기존 파일) | 수동 클릭이면 `QuestManager.Record(Click, 1)` |
| `Assets/07_Data/SO_QuestTable.asset` (새 에셋) | 확정 스펙의 값 표 |
| `Assets/01_Script/Tests/Editor/Quest/QuestTableAssetTests.cs` (새 파일) | 실제 에셋의 젬 합과 단계별 보상 증가 확인(AC1-8) |
| 프리팹 `UI_QuestButton`, `UI_QuestPopup`, `UI_QuestItem` | 위 스크립트를 붙이고 자식을 연결한다 |
| `GameScene` | `QuestManager` 오브젝트, `TopBar`에 `UI_QuestButton`, `HUD`에 꺼진 `UI_QuestPopup`, `Content`에 `UI_QuestItem`(이슈 1은 클릭 줄 1개, 이슈 2에서 3개) |
| `Docs/구조도.md` | 새 클래스와 연결 |

## AI가 정한 것

- 날짜와 초기화는 이슈 4에서 더한다. 이 이슈의 저장소는 진행도와 수령 단계만 저장한다.
- `UI_QuestItem`은 인스펙터에서 `QuestType`을 받는다. 줄을 코드로 만들지 않고 씬에 프리팹 3개를 둔다. 업그레이드 목록이 같은 방식이다.
- AC1-8은 실제 에셋 값을 보는 검사라 도메인 TDD로 만들 수 없다. 에셋을 만드는 이 단계(issue-finish)에서 별도 테스트 파일로 확인한다.
- AC1-10의 지연 저장은 매니저의 시간 흐름이라 EditMode로 확인하지 않고 Play로 확인한다.
- 업그레이드 구매와 골드 획득량 줄은 데이터와 엔티티는 만들지만 화면과 기록 연결은 이슈 2에서 한다.

## 테스트 시나리오

표는 확정 스펙의 값(클릭 줄 목표 50, 150, 400, 800, 1500, 보상 골드 200, 골드 500, 젬 3, 골드 2000, 젬 7)을 기준으로 한다.

- [x] [정상] QuestTableSO.Validate — 줄 3개, 단계 5개, 목표 증가, 보상 양수면 예외가 나지 않는다
- [x] [경계] QuestTableSO.Validate — 줄이 2개면 InvalidOperationException이 난다
- [x] [경계] QuestTableSO.Validate — 줄이 4개면 InvalidOperationException이 난다
- [x] [경계] QuestTableSO.Validate — 한 줄의 단계가 4개면 InvalidOperationException이 난다
- [x] [예외] QuestTableSO.Validate — 첫 단계 목표가 0이면 InvalidOperationException이 난다
- [x] [예외] QuestTableSO.Validate — 둘째 단계 목표가 첫 단계와 같으면 InvalidOperationException이 난다
- [x] [예외] QuestTableSO.Validate — 보상이 0이면 InvalidOperationException이 난다
- [x] [예외] QuestTableSO.Validate — 보상이 음수면 ArgumentOutOfRangeException이 난다
- [x] [경계] Quest.CanClaim — 진행도 49이면 받을 수 없고 1을 더해 50이면 받을 수 있다
- [x] [정상] Quest.TryClaim — 진행도 67에서 1단계를 받으면 수령 단계 1, 진행도 67, 현재 목표 150이다
- [x] [정상] Quest.TryClaim — 1단계를 받으면 골드 200을 돌려준다
- [x] [정상] Quest.TryClaim — 3단계를 받으면 젬 3을 돌려준다
- [x] [예외] Quest.TryClaim — 같은 단계를 두 번 받으려 하면 두 번째는 false이고 수령 단계는 1이다
- [x] [정상] Quest.DisplayProgress — 2단계에서 진행도 67이면 67이고 받을 수 없다
- [x] [경계] Quest.DisplayProgress — 1단계에서 진행도 200이면 50이다
- [x] [예외] Quest.AddProgress — 음수면 ArgumentOutOfRangeException이 난다
- [x] [예외] Quest 생성자 — 수령 단계가 6이면 ArgumentOutOfRangeException이 난다
- [x] [예외] Quest 생성자 — 진행도가 음수면 ArgumentOutOfRangeException이 난다
- [x] [정상] PlayerPrefsQuestRepository.Load — 저장값이 없으면 진행도 0, 수령 단계 0이다
- [x] [정상] PlayerPrefsQuestRepository.Load — 진행도 67, 수령 단계 1을 저장하고 불러오면 같은 값이다
- [x] [정상] PlayerPrefsQuestRepository.Load — 한 이메일에 저장해도 다른 이메일은 진행도 0이다
- [x] [정상] PlayerPrefsQuestRepository.Load — 클릭 줄을 저장해도 골드 줄은 진행도 0이다
- [x] [경계] PlayerPrefsQuestRepository.Load — 수령 단계 저장값이 9면 5로 맞춘다

## 완료 조건 대조

| 완료 조건 | 시나리오 |
|---|---|
| AC1-1 | CanClaim 49와 50 |
| AC1-2 | TryClaim 진행도 67에서 1단계 |
| AC1-3 | TryClaim 두 번 |
| AC1-4 | DisplayProgress 2단계 67 |
| AC1-5 | DisplayProgress 1단계 200 |
| AC1-6 | TryClaim 골드 200, 젬 3 |
| AC1-7 | Validate 8개 |
| AC1-8 | issue-finish의 `QuestTableAssetTests` |
| AC1-9 | 저장소 4개 |
| AC1-10 | Play로 확인 |

## Play로 확인

- [x] AC1-10. Given 진행도가 바뀐 직후, When 5초가 지나기 전에 읽으면, Then 저장되지 않았을 수 있고 수령 직후는 즉시 저장되어 있다. (클릭 49번 직후 저장값 없음, 9초 뒤 49. 수령 직후 수령 단계 1과 진행도 50이 바로 저장됨)
- [x] AC1-11. Given 게임 씬, When `UI_QuestButton`을 누르면, Then `UI_QuestPopup`이 열리고 `CloseButton`으로 닫힌다. 팝업은 자동으로 열리지 않는다. (시작 시 꺼짐, 버튼 뒤 켜짐, 닫기 뒤 꺼짐)
- [x] AC1-12. Given 팝업이 열린 상태, When 카피바라를 수동 클릭하면, Then 클릭 줄의 `ProgressText`와 진행 바가 실시간으로 오른다. (수동 49번 뒤 "49 / 50", 바 0.98, 받기 비활성)
- [x] AC1-13. Given 클릭 줄이 1단계 목표를 달성, When `ClaimButton`을 누르면, Then 골드가 200 오르고 줄이 2단계 목표로 바뀐다. 자동 클릭은 클릭 횟수를 올리지 않는다. (자동 5번 뒤 49 그대로. 수동 1번 뒤 받기 활성. 수령하면 골드 +200, "150회 클릭하기", "50 / 150", 보상 +500. 두 번째 수령은 골드 +0)
- [x] AC1-14. Given 진행도가 있는 상태, When 게임을 종료하고 다시 켜면, Then 진행도와 단계가 유지된다. (진행도 53에서 Play를 멈추고 다시 켜 로그인하면 "150회 클릭하기", "53 / 150")

## 눈으로 판정

- AC1-15. Given 클릭 줄, When 진행 중에서 수령 가능으로 바뀌면, Then 행 배경, 진행 바, 버튼 스프라이트가 어색하지 않게 바뀐다.

## 리팩터링 점검

고칠 것 없음. 중복, 이름, 단일 책임, 매직 넘버, 규칙 위반을 점검했다. 테스트용 JSON 생성은 세 테스트 파일이 함께 쓰므로 `QuestTestData` 하나로 모았다.

## 구현 중 정한 것

- 저장 키는 `{이메일}_Quest_{종류}_Progress`(문자열, double 왕복 형식)와 `{이메일}_Quest_{종류}_Claimed`(정수)다. PlayerPrefs에 double이 없어 float로 잃는 정밀도를 피했다.
- `QuestManager`는 진행도가 처음 바뀐 때부터 5초 뒤, 일시정지, 오브젝트 파괴(종료와 씬 전환) 때 남은 진행도를 저장한다.
- `UI_QuestButton`은 `TopBar`의 룰렛 버튼 왼쪽(279, 44)에 두었다. 기존 버튼 간격 90을 따랐다.
- 수령 버튼의 비활성 모양은 프리팹 버튼의 SpriteSwap(비활성 = 진행 중 스프라이트)을 그대로 쓴다.
- 이 이슈에서는 클릭 줄 하나만 `Content`에 두었다. 나머지 두 줄은 이슈 2에서 둔다.
- 사람 판정용 사전 준비 `quest-claimable`(`Editor/Verification/QuestVerifySetups.cs`)을 만들어 `checklist.json`에 `quest-AC1-15`로 넣었다. 같은 경로로 한 번 실행해 "50 / 50", 수령 가능 배경, "받기"가 되는 것을 확인했다.
