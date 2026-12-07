---
paths:
  - Assets/01_Script/InGame/**/*.cs
---

# 인게임 스크립트 규칙

## 폴더 구성

- 기능 단위로 `Capybara`, `Feedback`, `DamageFloater` 폴더를 나눈다.
- 화면 UI 스크립트는 아웃게임 영역에 속하므로 `Assets/01_Script/OutGame/UI`에 둔다.

## 입력과 클릭 흐름

- `Clicker`와 `AutoClicker`는 `UpgradeManager`에서 `ClickPower`·`AutoPower`를 읽어 `Capybara.Hit`을 호출한다.
- 수동 클릭 입력은 신형 Input System의 `Pointer.current`만 사용한다.

## 피격과 피드백 확장

- `Capybara.Hit`은 `ClickInfo`를 생성해 `FeedbackContainer.PlayAll`로 연출을 실행하고, 재화 지급은 `CurrencyManager.Add` 호출에 위임한다.
- 새 타격 연출은 `IFeedback` 인터페이스를 구현한 `MonoBehaviour`로 추가하며, `FeedbackContainer`가 자식 오브젝트에서 자동 수집해 실행한다.
