# 이슈 2. 업그레이드 구매와 골드 획득량 줄

## 시그니처

새 도메인 타입과 멤버는 없다. 줄 종류와 관계없이 단계 판정은 이슈 1의 `Quest`가 하므로, 이 이슈는 기록 연결과 화면 배치다.

- 업그레이드 구매 기록: `PurchaseUpgradeUseCase.Execute`가 `UpgradeManager.TryLevelUp`에 성공했을 때만 `QuestManager.Record(QuestType.UpgradePurchase, 1d)`를 부른다.
- 골드 획득량 기록: `Capybara.Hit`이 `CurrencyManager.Add`로 지급한 값(피버 배수 적용 후)을 `QuestManager.Record(QuestType.GoldEarned, dealtDamage)`로 기록한다. 퀘스트 보상(`ClaimQuestUseCase`)과 출석 보상(`ClaimAttendanceUseCase`)은 `Capybara.Hit`을 거치지 않으므로 세지 않는다.
- 테스트 파일: `Assets/01_Script/Tests/Editor/Quest/QuestTableAssetTests.cs`에 줄별 목표 확인을 더한다.

## 연결 파일 목록

| 파일 | 할 일 |
|---|---|
| `OutGame/Upgrade/2.UseCase/PurchaseUpgradeUseCase.cs` (기존 파일) | 레벨업 성공 때 업그레이드 구매 기록 |
| `InGame/Capybara/Capybara.cs` (기존 파일) | 지급한 골드를 골드 획득량으로 기록 |
| `Assets/01_Script/Tests/Editor/Quest/QuestTableAssetTests.cs` | 줄별 목표가 확정 스펙 표와 같은지 확인 |
| `GameScene` | `Content`에 `QuestItem_UpgradePurchase`, `QuestItem_GoldEarned`를 클릭 줄 다음에 둔다 |
| `Docs/구조도.md` | `PurchaseUpgradeUseCase → QuestManager` 연결 |

## AI가 정한 것

- AC2-1은 줄 종류와 무관한 `Quest` 규칙이라 이슈 1의 `CanClaim` 시나리오가 이미 확인한다. 같은 결과라 도메인 테스트를 다시 만들지 않고, 업그레이드 줄의 목표가 3인지는 에셋 테스트로 확인한다.
- AC2-2부터 AC2-5는 매니저와 UseCase의 연결 규칙이라 EditMode 도메인 테스트로 만들 수 없다. Play로 확인한다.
- 그래서 이 이슈의 tdd-red와 tdd-green은 새 도메인 코드 없이 지나가고, 에셋 테스트는 issue-finish에서 더한다.

## 테스트 시나리오

- [x] [정상] Quest.CanClaim — 이슈 1의 「진행도 49이면 받을 수 없고 50이면 받을 수 있다」가 줄 종류와 관계없이 확인한다(AC2-1의 규칙)
- [x] [정상] SO_QuestTable 에셋 — 줄 목표가 클릭 50~1500, 업그레이드 3~40, 골드 500~200000으로 확정 스펙과 같다(AC2-1의 값)

## 완료 조건 대조

| 완료 조건 | 확인 |
|---|---|
| AC2-1 | 이슈 1의 `Quest.CanClaim` 테스트와 에셋 목표 테스트 |
| AC2-2 ~ AC2-5 | Play로 확인 |

## Play로 확인

- [x] AC2-2. Given 골드가 부족해 레벨업에 실패, When 구매를 시도하면, Then 업그레이드 구매 진행도는 오르지 않는다. (골드 4에서 클릭 +1 구매 실패, 진행도 0 → 0)
- [x] AC2-3. Given 골드 획득량 줄, When 클릭 수입 골드를 기록하면, Then 그 값만큼 진행도가 오른다. 자동 수입도 같다. (수동 1골드 4 → 5, 자동 3골드 → 8)
- [x] AC2-4. Given 퀘스트 보상 골드를 받은 직후, When 골드 획득량 진행도를 보면, Then 변하지 않는다. 출석 골드도 같다. (퀘스트 보상은 AC2-8로 확인. 출석은 서버 연결이 안 돼 수령할 수 없어, 출석 UseCase와 같은 `CurrencyManager.Add` 1000 직접 호출로 확인: 8 → 8)
- [x] AC2-5. Given 피버 중 지급 골드가 피버 배수가 적용된 값, When 기록하면, Then 배수가 적용된 값이 진행도에 더해진다. (피버 배수 2에서 데미지 1 클릭: 지급 +2, 진행도 +2)
- [x] AC2-6. Given 팝업이 열린 상태, When 업그레이드를 구매하면, Then 업그레이드 구매 줄 진행도가 1 오른다. (구매 성공, 0 → 1, 화면 "1 / 3")
- [x] AC2-7. Given 팝업이 열린 상태, When 카피바라를 클릭하고 자동 수입이 들어오면, Then 골드 획득량 줄 진행도가 오른다. (화면 "8 / 500". 확인 전에도 AutoClicker 수입으로 4가 쌓여 있었음)
- [x] AC2-8. Given 퀘스트 보상 골드를 수령, When 골드 획득량 줄을 보면, Then 진행도가 오르지 않는다. (클릭 줄 수령 골드 +200, 골드 획득량 58 → 58)
- [x] AC2-9. Given 팝업이 열린 상태, When 목록을 보면, Then 줄 3개가 클릭, 업그레이드, 골드 순서로 보이고 `NameText`가 SO 문구로 채워진다. ("50회 클릭하기", "업그레이드 3회 구매하기", "골드 500 획득하기" 순서)

## 눈으로 판정

없음. 이 이슈는 시청각 판정 조건이 없다.

## 리팩터링 점검

고칠 것 없음. 바뀐 코드는 기록 호출 두 줄과 테스트 하나다.
