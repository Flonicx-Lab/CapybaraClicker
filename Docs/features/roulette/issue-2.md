# 이슈 2. 회전 중 조작

## 시그니처

공개 멤버는 없다. `UI_RoulettePopup`의 비공개 멤버만 바뀐다.

```csharp
// Assets/01_Script/OutGame/UI/UI_RoulettePopup.cs (기존 파일에 추가)
private bool _isSpinning;     // 회전 중인지
private float _endAngle;      // 이번 회전이 멈출 휠 각도
private void FinishSpin();    // 휠을 _endAngle에 맞추고 _isSpinning을 풀고 ReleaseDisplay를 호출한다
```

- `OnSpinButtonClicked`: `_isSpinning`이면 바로 반환한다. 회전을 시작하면 `_spinButton.interactable`을 끈다.
- `SpinRoutine`: 끝날 때 `FinishSpin`을 호출한다. 결과 문구는 그대로 둔다.
- `OnDisable`: `_isSpinning`이면 `FinishSpin`을 호출한다. 닫기 버튼과 다른 경로의 닫힘이 모두 정지로 처리된다.
- `OnEnable`: `_spinButton.interactable`을 켠다. 다시 열면 당첨 칸에 멈춘 상태이고 돌리기가 활성이다.
- 테스트 파일은 없다.

## 테스트 시나리오

없음. 회전 상태는 `MonoBehaviour`와 코루틴이라 EditMode로 확인할 수 없고, 이슈 2의 EditMode 완료 조건도 없다. Play로 확인한다.

## Play로 확인

- [x] AC2-1. Given 회전 중이다, When 돌리기를 연달아 누른다, Then 돌리기는 비활성이고 차감과 지급은 한 번만 일어난다. (3번 눌러 젬 +1, interactable false)
- [x] AC2-2. Given 회전 중이다, When `CloseButton`을 누른다, Then 팝업이 닫힌다. (activeSelf false)
- [x] AC2-3. Given 회전 중 팝업을 닫았다, When 닫히는 순간, Then 상단 젬이 지급된 값으로 오른다. (회전 중 1, 닫은 뒤 2)
- [x] AC2-4. Given 회전 중 닫았다, When 다시 연다, Then 당첨 칸에 멈춘 상태이고 돌리기가 활성이다. (0번 칸 범위 312~348 안인 331.9도, interactable true)

Play 확인은 EditMode 스크립트 호출(`onClick.Invoke`)로 한 번에 실행했다. 실제 마우스 클릭 경로는 사람이 QA에서 본다.

## 눈으로 판정

없음. 버튼 상태와 닫기는 기능이라 AI가 확인한다.
