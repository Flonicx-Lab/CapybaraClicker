# 이슈 3. 모두 받기와 빨간 점, 완료 상태

## 시그니처

```csharp
// Assets/01_Script/OutGame/Quest/4.Domain/IReadOnlyQuest.cs (멤버 추가)
bool IsCompleted { get; } // 모든 단계를 받았다

// Assets/01_Script/OutGame/Quest/4.Domain/Quest.cs (메서드 추가)
public List<Currency> ClaimAll(); // 달성한 단계를 앞에서부터 모두 받고 보상을 받은 순서대로 돌려준다
```

- `ClaimAll`: 받을 단계가 없으면 빈 목록을 돌려주고 상태를 바꾸지 않는다.
- `IsCompleted`는 이슈 1에서 `CanClaim` 계산에 쓰려고 `Quest`에 이미 만들어 두었다. 인터페이스에 올리기만 하므로 처음부터 통과한다.
- 테스트 파일: `Assets/01_Script/Tests/Editor/Quest/QuestTests.cs`에 더한다.

## 연결 파일 목록

| 파일 | 할 일 |
|---|---|
| `OutGame/Quest/3.Manager/QuestManager.cs` | `HasClaimable`(받을 단계가 있는 줄이 하나라도 있는가), `ClaimAll()`(모든 줄의 달성 단계를 받고 바뀐 줄을 즉시 저장, 변경 알림 한 번) |
| `OutGame/Quest/2.UseCase/ClaimAllQuestsUseCase.cs` (새 파일) | `CanExecute()`, `Execute()`. 모두 받고 보상을 `CurrencyManager.Add`로 지급 |
| `OutGame/UI/UI_QuestPopup.cs` | `ClaimAllButton` 입력, 받을 단계가 있을 때만 활성 |
| `OutGame/UI/UI_QuestButton.cs` | `RedDot`을 받을 단계가 있을 때만 켠다 |
| `OutGame/UI/UI_QuestItem.cs` | 5단계를 받은 줄은 완료 스프라이트와 "완료" 글자, 버튼 비활성 |
| 프리팹 `UI_QuestPopup`, `UI_QuestButton`, `UI_QuestItem` | 새 필드 연결 |
| `Assets/01_Script/Editor/Verification/QuestVerifySetups.cs`, `Docs/Verify/checklist.json` | AC3-11 사전 준비와 항목 |
| `Docs/구조도.md` | 새 UseCase와 연결 |

## AI가 정한 것

- 여러 줄을 한 번에 받는 것(AC3-2)과 빨간 점(AC3-6)은 매니저가 줄을 모으는 일이라 EditMode 도메인 테스트 대신 Play로 확인한다. 줄 하나의 규칙(`ClaimAll`, `CanClaim`)은 도메인 테스트로 확인한다.
- 완료한 줄의 버튼은 비활성 스프라이트를 완료 버튼으로 바꾼다. 프리팹 버튼은 SpriteSwap이라 비활성일 때 비활성 스프라이트가 보인다.
- 완료한 줄은 진행 바 배경, 채움, 아이콘 테두리도 완료 스프라이트로 바꾼다. 스프라이트 묶음(`Quest_*_Complete`)이 제공되어 있어서다.

## 테스트 시나리오

- [x] [정상] Quest.ClaimAll — 진행도 150에서 1, 2단계가 달성됐으면 골드 200, 골드 500을 돌려주고 수령 단계 2, 현재 목표 400이다
- [x] [예외] Quest.ClaimAll — 받을 단계가 없으면 빈 목록이고 수령 단계는 그대로다
- [x] [경계] Quest.TryClaim — 진행도 150에서 1, 2단계가 달성돼도 한 번에 1단계만 받는다
- [x] [경계] Quest.IsCompleted — 진행도 1500에서 다섯 단계를 모두 받으면 완료이고 더 받을 수 없다
- [x] [정상] Quest.IsCompleted — 네 단계까지 받았으면 완료가 아니다

## 완료 조건 대조

| 완료 조건 | 시나리오 |
|---|---|
| AC3-1 | ClaimAll 진행도 150 |
| AC3-2 | Play로 확인 |
| AC3-3 | ClaimAll 빈 목록 |
| AC3-4 | TryClaim 진행도 150 |
| AC3-5 | IsCompleted 다섯 단계, 네 단계 |
| AC3-6 | 이슈 1의 CanClaim 시나리오와 Play로 확인 |

## Play로 확인

- [x] AC3-7. Given 수령 가능한 줄이 하나 이상, When `ClaimAllButton`을 누르면, Then 달성된 모든 단계의 보상이 오르고 줄들이 다음 단계로 바뀐다. (클릭 150번 뒤 모두 받기: 골드 +700, 클릭 줄 "400회 클릭하기 150 / 400", 받기 비활성)
- [x] AC3-8. Given 수령 가능한 단계가 없음, When 팝업을 보면, Then `ClaimAllButton`은 비활성이다. (새 계정에서 비활성)
- [x] AC3-9. Given 수령 가능한 단계가 있음, When `UI_QuestButton`을 보면, Then `RedDot`이 켜져 있고 모두 받으면 꺼진다. (처음 꺼짐, 클릭 150번 뒤 켜짐, 모두 받기 뒤 꺼짐)
- [x] AC3-10. Given 5단계를 수령, When 그 줄을 보면, Then `ClaimButton` 글자가 "완료"이고 비활성이다. (클릭 1500번 뒤 모두 받기: 골드 +2700(클릭 2000, 골드 줄 700), 젬 +10. "완료", 비활성, 행·바·테두리·버튼이 Complete 스프라이트)

## 눈으로 판정

- AC3-11. Given 5단계 수령 완료한 줄, When 보면, Then 완료 스프라이트로 바뀌어 다른 줄과 구분이 자연스럽다.

## 리팩터링 점검

고칠 것 없음. `UI_QuestItem`의 상태가 셋이 되어 규칙서 2.7에 따라 열거형과 `switch`로 나눴다.

## 구현 중 정한 것과 발견

- tdd-red에서 새 테스트 5개 중 2개는 처음부터 통과했다. 개별 수령이 한 단계만 받는 규칙과 네 단계 미완료는 이슈 1의 `TryClaim`과 `IsCompleted`가 이미 지킨다.
- 1500 같은 큰 목표는 프로젝트 숫자 형식(`ToFormattedString`)으로 "1.50K회 클릭하기", "1.50K / 1.50K"로 보인다. 확정 스펙의 예는 "50회 클릭하기"뿐이라 정하지 않은 표시다.
- 사람 판정용 사전 준비 `quest-completed`를 만들고 `checklist.json`에 `quest-AC3-11`로 넣었다. 같은 경로로 실행해 클릭 줄 "완료", 업그레이드 줄 "진행 중", 골드 줄 "받기"(클릭 수입 1500으로 1, 2단계 달성)를 확인했다.
