# 이슈 1. 출석창에서 7일치 보상 보기

## 시그니처

### EditMode 테스트 대상

```csharp
// Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceRewardSpec.cs
[Serializable]
public class AttendanceRewardSpec
{
    public Currency Reward { get; }
}

// Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceRewardTableSO.cs
public class AttendanceRewardTableSO : ScriptableObject
{
    public IReadOnlyList<AttendanceRewardSpec> Specs { get; }
    public void Validate();
}

// Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs
public class Attendance
{
    public const int CycleLength = 7;   // 이슈 1에서는 이 상수만 쓴다
}

// Assets/01_Script/Core/Number/NumberExtension.cs (기존 코드 재사용)
public static string ToFormattedString(this double value);
```

### 화면 연결 대상 (Play로 확인)

```csharp
// Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs
public Currency GetReward(int dayIndex);   // dayIndex는 0~6

// Assets/01_Script/OutGame/UI/
public class UI_AttendanceButton : MonoBehaviour   // 공개 멤버 없음
public class UI_AttendancePopup : MonoBehaviour    // 공개 멤버 없음
public class UI_AttendanceSlot : MonoBehaviour
{
    public void SetReward(int dayNumber, Currency reward, Sprite icon);   // dayNumber는 1~7
}
```

### 실패하는 경우

| 언제 | 결과 |
|---|---|
| `Validate`: 항목이 7개가 아님 | `InvalidOperationException` |
| `Validate`: 수량이 0 | `InvalidOperationException` |
| `Validate`, `Reward`: 수량이 음수, NaN, 무한대 | `ArgumentOutOfRangeException` |
| `Validate`, `Reward`: 재화 종류가 유효하지 않음 | `ArgumentOutOfRangeException` |
| 매니저 `Awake`: 보상 표가 연결되지 않음 | `InvalidOperationException` |
| `GetReward`: `dayIndex`가 범위 밖 | `ArgumentOutOfRangeException` |
| `ToFormattedString`: NaN, 무한대 | 예외 없이 `"0"` 반환 |

### 에셋

보상 표 에셋은 테스트를 받은 뒤 사람이 Unity Editor에서 만든다.

## 테스트 시나리오

### 정상

- [x] [정상] AttendanceRewardSpec.Reward — 재화 종류와 수량이 올바르면 같은 값의 Currency를 돌려준다
- [x] [정상] AttendanceRewardTableSO.Specs — 항목 7개를 넣으면 넣은 순서대로 7개를 돌려준다
- [x] [정상] AttendanceRewardTableSO.Validate — 항목 7개의 재화와 수량이 올바르면 예외가 나지 않는다
- [x] [정상] NumberExtension.ToFormattedString — 1000이면 "1.00K"를 돌려준다
- [x] [정상] NumberExtension.ToFormattedString — 1000000이면 "1.00M"을 돌려준다

### 경계

- [x] [경계] AttendanceRewardTableSO.Validate — 항목이 0개면 InvalidOperationException이 난다
- [x] [경계] AttendanceRewardTableSO.Validate — 항목이 6개면 InvalidOperationException이 난다
- [x] [경계] AttendanceRewardTableSO.Validate — 항목이 8개면 InvalidOperationException이 난다
- [x] [경계] AttendanceRewardTableSO.Validate — 수량이 0인 항목이 있으면 InvalidOperationException이 난다
- [x] [경계] AttendanceRewardTableSO.Validate — 7번째 항목만 수량이 0이면 InvalidOperationException이 난다
- [x] [경계] AttendanceRewardTableSO.Validate — 모든 수량이 1이면 예외가 나지 않는다
- [x] [경계] NumberExtension.ToFormattedString — 999면 "999"를 돌려준다
- [x] [경계] NumberExtension.ToFormattedString — 999999면 "1.00M"을 돌려준다

### 예외

- [x] [예외] AttendanceRewardTableSO.Validate — 수량이 음수인 항목이 있으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardTableSO.Validate — 정의되지 않은 재화 종류가 있으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardTableSO.Validate — 재화 종류가 CurrencyType.Count면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardSpec.Reward — 수량이 NaN이면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardSpec.Reward — 수량이 무한대면 ArgumentOutOfRangeException이 난다
- [x] [예외] NumberExtension.ToFormattedString — NaN이면 "0"을 돌려준다

## Play로 확인

- AC1-5. Given 게임 화면에 들어온 직후, When 아무것도 누르지 않으면, Then 출석창은 닫혀 있다.
- AC1-6. Given 게임 화면, When `AttendanceButton`을 누르면, Then 출석창이 화면 안에 열리고 7칸이 보상 표와 같은 재화, 수량, 아이콘을 보여 준다.
- AC1-7. Given 열린 출석창, When 처음 보면, Then `Confetti`는 꺼져 있고 7일차 장식은 켜져 있다.
- AC1-8. Given 열린 출석창, When `CloseButton`을 누르면, Then 출석창이 닫힌다.
