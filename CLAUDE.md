# CLAUDE.md

<!-- 게임 · 범위 · 용어 · 파일 자리 · UI · 입력 절은 프로젝트를 읽고 /init으로 더한다. 확인한 사실만 적는다. -->

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다. 게임 스크립트는 Assets/01_Script에 둔다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Player, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 [SerializeField] private _camelCase로 쓴다. public 필드를 쓰지 않는다.
- Awake, Update 같은 Unity 메서드에도 private을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

## 커밋

- 커밋 메시지는 `type: 설명` 형식이다. type은 asset, build, chore, ci, docs, feat, fix, perf, refactor, revert, style, test 중 하나다.
- .husky/pre-commit이 .editorconfig 기준으로 Assets/01_Script의 C# 파일을 검사하고, .husky/commit-msg가 메시지 형식을 검사한다. 훅을 건너뛰지 않는다.
- 에셋과 .meta 파일은 함께 커밋한다.

## 파일 다루기

- Unity가 생성한 파일과 폴더(*.csproj, *.sln, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 한다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 요청에 없는 기능은 추가하지 않는다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
