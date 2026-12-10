# AGENTS.md

이 파일은 지침만 담는다. 현재 상태(있다, 없다, 아직)는 적지 않는다. 상태는 프로젝트를 직접 읽어 확인한다.

## 코드 규칙

- 코드를 쓰거나 고치기 전에 Docs/코드스타일_요약.md를 읽고 따른다. 코드 이름, 구조, 주석, 형식, 승인과 보고, 커밋이 여기에 있다. 판단이 애매할 때만 Docs/코드스타일_규칙서.md에서 해당 번호 항목을 읽는다.
- 코드를 쓰거나 고치기 전에 루트의 .editorconfig도 읽는다. 정적 필드 `s_` 접두사 같은 이름 규칙이 여기에 있다. 요약에는 다 들어 있지 않다.
- Claude는 요약과 .editorconfig를 읽기 전에는 훅이 .cs 쓰기와 수정을 막는다.

- 구조도(9.6)는 Docs/구조도.md에 둔다.

### 규칙서 예외

- 1.19 폴더 이름: 직접 만든 최상위 폴더는 이 프로젝트의 `번호_이름` 형식(`01_Script`)을 쓴다.
- 1.21 UI 이름: UI 스크립트는 `UI_` 접두사를 쓴다(`UI_Currency`).
- 2.11 네임스페이스: 쓰지 않는다.
- 10.2 커밋 종류: asset, build, ci, revert도 쓴다. 에셋만 바꾼 커밋은 asset이다.
- 9.6 구조도 갱신: 이슈 목록이 있는 기능은 마지막 이슈에서 기능 전체의 변경을 한 번에 반영한다.
- 0.4, 2.4, 7.10, 9.1, 9.2 승인: 스펙과 이슈 목록이 확정된 기능은 끝날 때까지 승인 없이 진행한다. 이때 9.3의 승인 안 된 변경은 확정 스펙 범위 밖의 변경으로 본다. 스펙에 없는 결정, 3회 연속 실패, 에디터 타임아웃, 연결 파일 목록 밖 기존 파일 수정은 멈추고 묻는다.

## 입력

- 신형 Input System만 쓴다. 누름은 Pointer.current로 받는다. Input.GetMouseButtonDown 같은 UnityEngine.Input은 쓰지 않는다.
- uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 쓴다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 쓴다.

## 파일 다루기

- 새 에셋은 Assets 아래의 번호 폴더 중 맞는 곳에 둔다.
- 애니메이션 클립과 Animator Controller는 요청 없이 고치지 않는다.
- Unity가 생성한 파일과 폴더(*.csproj, *.sln, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 한다. .meta 파일은 에셋과 함께 다룬다.

## 커밋

커밋하기 전에 매번 아래를 직접 확인한다. 훅에서 막혀 다시 시도하는 일을 없앤다.

1. 메시지 첫 줄은 `종류: 한국어 제목`이다. 종류는 feat, fix, refactor, perf, docs, test, chore, style, asset, build, ci, revert 중 하나다.
2. 첫 줄 다음에 빈 줄을 두고, 왜 바꿨는지 본문을 1줄 이상 쓴다.
3. Assets/01_Script의 .cs 파일이 들어가면 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 먼저 실행해 통과시킨다.
4. 씬(.unity)은 Force Text(YAML)로 저장된 것만 커밋한다. 파일 첫 줄이 `%YAML`이어야 한다.

- 훅(.husky/pre-commit, .husky/commit-msg)을 건너뛰지 않는다.
- 에셋과 .meta 파일은 함께 커밋한다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 요청에 없는 기능은 추가하지 않는다.
- 검증된 기본 원칙을 먼저 지킨다. 편의나 완성도 추가를 이유로 기본을 벗어나지 않는다.
- 수정은 증상이 아니라 원인을 고친다. 임시방편이면 임시방편임을 밝히고 근본 교정안을 함께 낸다.
- 검증은 무엇이 바뀌었고 무엇이 망가질 수 있는지 정한 뒤, 그것만 한 번씩 확인한다. 바뀌지 않은 부분은 다시 확인하지 않고, 보고에는 결과와 근거만 적는다.
- 에디터 명령이 한 번이라도 타임아웃되면 저장·리로드 확인 창이 떠 있다고 보고 기다리지 않는다. 바로 멈추고 사령관께 에디터 화면을 봐 달라고 요청한다.
- 규칙은 CLAUDE.md와 AGENTS.md에 같은 내용으로 더한다. 두 파일은 첫 줄 제목만 다르다. GEMINI.md는 CLAUDE.md를 불러온다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
- Play 확인은 Play 시작 뒤 `VerifyGameEntry.SignInAndLoadGame(VerifyGameEntry.AiEmail)`로 들어가고, Play를 끈 뒤 `VerifyGameEntry.DeleteVerifyData()`로 검증 계정의 저장값을 모두 지운다. 사람 검증의 사전 준비는 `VerifyGameEntry.EnterFresh(VerifyGameEntry.HumanEmail)`로 시작한다.
- 작업 브랜치마다 Docs/features/{기능}/process-notes.md에 진행 중 드러난 문제와 조치를 적는다. 브랜치를 머지하기 전에 훑어 반복될 원인을 규칙 후보로 보고한다.

## 영역별 규칙

- 인게임 스크립트(`Assets/01_Script/InGame`): @.claude/rules/ingame.md
- 아웃게임 스크립트(`Assets/01_Script/OutGame`): @.claude/rules/outgame.md
