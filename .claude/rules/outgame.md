---
paths:
  - Assets/01_Script/OutGame/**/*.cs
  - Assets/01_Script/UI/**/*.cs
---

# 아웃게임 스크립트 규칙

## 도메인 폴더 구성

- 아웃게임 기능은 `Assets/01_Script/OutGame/<도메인>/` 아래에 `Domain`, `Repository`, `Manager`, `UseCase` 폴더로 나눈다.
- 화면 스크립트는 `Assets/01_Script/OutGame/UI/`에 모아 둔다.

## 다섯 계층의 역할

1. Presentation(UI)
   매니저의 변경 이벤트를 구독해 화면을 갱신하고, 사용자 입력을 `UseCase`나 `Manager`에 전달한다.
   계산이나 저장 로직을 직접 두지 않는다. (예: `UI_Currency`, `UI_UpgradeItem`)

2. UseCase
   여러 도메인이 협력하는 시나리오의 실행 가능 여부를 검사하고 순서를 조합해 실행한다.
   상태는 직접 보관하지 않고 `Manager` 호출로 기능을 완결한다. (예: `PurchaseUpgradeUseCase`)

3. Manager
   `SingletonBehaviour`를 상속해 씬에서 도메인 객체를 보관·초기화하고, 저장소를 통해 영구 반영한 뒤 변경 이벤트를 발행한다.
   재화 입출금이나 파워 계산처럼 단일 도메인 중심의 진입점을 제공한다. (예: `CurrencyManager`, `UpgradeManager`)

4. Domain
   Unity 엔진이나 저장 방식과 무관한 순수 C# 규칙·검증·계산을 맡는다.
   기획 데이터 테이블과 외부 노출용 읽기 전용 인터페이스도 이 계층에 둔다. (예: `Currency`, `Upgrade`, `IReadOnlyUpgrade`)

5. Repository
   데이터 영구 저장과 불러오기 인터페이스 및 구현체를 둔다.
   저장 기술의 세부 사항을 도메인과 매니저에서 분리한다. (예: `ICurrencyRepository`, `PlayerPrefsUpgradeRepository`)

## 참조 방향과 예외

- 기본 참조 방향은 위에서 아래(`UI → UseCase → Manager → Domain`, `Manager → Repository`)로만 향한다.
- 아래 계층은 위 계층을 직접 참조하지 않는다.
- 예외는 역방향 이벤트 알림과 의존성 역전뿐이다. `Manager`는 이벤트 발행으로 `UI`에 변화를 알리고, `Repository` 구현체는 저장 인터페이스를 구현한다.

## 구성 요소 배치와 규칙

- 값 객체: 불변 `struct`로 `Domain`에 두고 생성 시 유효성을 검증하며, 동일성 비교와 연산을 스스로 처리한다. (예: `Currency`)
- 엔티티: `Domain`에 두고 상태 변경 메서드로만 규칙을 지키며, 외부에 넘길 때는 `IReadOnly` 인터페이스로 직접 수정을 막는다. (예: `Upgrade`, `IReadOnlyUpgrade`)
- 저장소: `Repository` 폴더에 인터페이스와 구현체를 함께 두며, 키 생성과 직렬화 형식은 구현체 내부에 캡슐화한다. (예: `IUpgradeRepository`, `PlayerPrefsUpgradeRepository`)
- 유스케이스: `UseCase` 폴더에 두고 `CanExecute`와 `Execute`로 조건 검증과 실행을 분리한다. 여러 매니저를 조합할 때만 쓰며 매니저끼리의 직접 의존을 막는다.
