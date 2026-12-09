# ProjectSetup

Unity 프로젝트에 Claude Code · Git · Husky.Net 하네스를 설치한다. 다른 Unity 프로젝트에는 `setup.bat`과 `Tools/ProjectSetup` 폴더를 프로젝트 루트에 복사해 쓴다.

## 실행

프로젝트 루트에서 실행한다.

| 명령 | 하는 일 |
| --- | --- |
| `setup.bat` | 규칙·훅 설치, Git 저장소 준비, Unity CLI·MCP 연결, 검증 |
| `setup.bat -Publish` | 위 작업 뒤 첫 커밋을 만들고 비공개 GitHub 저장소에 올린다. GEMINI_API_KEY 등록을 묻는다 |
| `setup.bat -Mode Team` | 팀용 GitHub 구성으로 설치한다. 기본값 `Personal` |
| `setup.bat -ScriptDir "Assets/02_Scripts"` | 코드 검사 폴더를 바꾼다. 기본값 `Assets/01_Script` |
| `setup.bat -SkipUnity` | Unity CLI 단계를 건너뛴다 |
| `setup.bat -Force` | 검사·훅·워크플로 파일을 템플릿으로 덮어쓴다. `CLAUDE.md`, `AGENTS.md`, `GEMINI.md`, `Docs/코드스타일_*.md`, 에디터 도구는 덮어쓰지 않는다 |

여러 번 실행해도 된다. 이미 있는 파일은 유지하고, `.gitignore`와 `.gitattributes`는 빠진 줄만 더한다. 새로 Clone한 팀원도 한 번 실행한다.

## 개인용과 팀용

| 항목 | Personal | Team |
| --- | --- | --- |
| 코드 규칙 검사 `code-style.yml` | Push마다 | Push와 PR마다 |
| Gemini 리뷰 | `gemini-push-review.yml`: Push마다, 커밋 댓글 | `gemini-pr-review.yml`: PR마다, PR 댓글 |
| PR 템플릿 `pull_request_template.md` | 없음 | 있음 |

Gemini 리뷰는 저장소 시크릿 `GEMINI_API_KEY`가 있어야 동작한다. 리뷰 기준은 `GEMINI.md`이고, 코드 규칙은 `CLAUDE.md`와 코드스타일 요약을 불러와 쓴다.

## 미리 필요한 것

- Git, .NET SDK(Runtime 아님)
- `-Publish`를 쓸 때: GitHub CLI 로그인(`gh auth login`)
- Unity 단계: 프로젝트를 Unity 에디터로 열어 둔 상태
- 커밋 검사: 프로젝트 버전의 Unity가 Hub 기본 위치(`Program Files/Unity/Hub/Editor/<버전>`)에 있고, 프로젝트를 한 번 열어 `Library/ScriptAssemblies`가 생긴 상태. 다른 위치에 설치했으면 환경 변수 `UnityEditorDir`에 Editor 폴더를 지정한다

## 만드는 파일

| 파일 | 역할 |
| --- | --- |
| `.gitignore`, `.gitattributes` | Unity 생성 파일 제외, 줄바꿈 정리 |
| `.editorconfig` | 코드 규칙 기준(이름, 중괄호, var) |
| `Tools/Lint/Lint.csproj` | 검사 대상을 게임 스크립트 폴더로 제한. Unity DLL을 참조해 Unity 타입의 var 규칙도 판정 |
| `.config/dotnet-tools.json` | Husky.Net 버전 고정 |
| `.husky/pre-commit` | 바이너리 씬 차단, 500줄 넘은 파일 증가 차단, Unity 참조 확인, 코드 규칙 검사 |
| `.husky/commit-msg` | `type: 설명` 형식과 본문 1줄 이상 검사 |
| `CLAUDE.md` | 공통 규칙. 코드를 쓰기 전에 코드스타일 요약을 읽게 한다 |
| `AGENTS.md` | Codex · Antigravity용 규칙. `CLAUDE.md`와 같은 내용이며 제목만 다르다 |
| `GEMINI.md` | Gemini 리뷰 지침. `CLAUDE.md`와 코드스타일 요약을 불러온다 |
| `Docs/코드스타일_규칙서.md` | 코드 규칙 원본. 판단이 애매할 때 해당 번호 항목만 읽는다 |
| `Docs/코드스타일_요약.md` | AI가 코드를 쓰기 전에 읽고 따르는 코드 규칙 요약 |
| `.claude/hooks/require-style-read.sh` | Claude가 코드스타일 요약을 읽기 전에는 `.cs` 쓰기와 수정을 막는 훅. 세션에서 한 번 읽으면 통과 |
| `.claude/settings.json` | 위 훅을 연결. 이미 있으면 유지하므로, 기존 설정에는 훅 항목을 직접 더한다 |
| `<검사 폴더>/Editor/*.cs` | 에디터 도구. U: 씬 뷰 UI 레이어 토글, Play 진입 시 씬 자동 저장, Alt+←/→: 선택 기록 이동, Shift+F2: 활성 오브젝트 이름으로 일괄 번호 붙이기, TMP 동적 폰트 글자 캐시 정리(미리 채운 글자가 필요한 폰트는 Static으로 둔다) |
| `<검사 폴더>/Editor/KeyPose/` | Humanoid 키 자세 편집과 클립 굽기. `Tools/Animation/Key Pose Editor`, 대상은 Create > Animation > Key Pose Target으로 만든다 |
| `<검사 폴더>/Editor/Verification/` | 사령관 검증 목록. AI가 `Docs/Verify/checklist.json`에 항목을 넣고, `Tools/검증 목록` 창에서 실행·통과·실패를 누르면 `results.json`에 남는다. 장면 준비는 `[VerifySetup("이름")]` static 함수로 만든다 |
| `.github/workflows/*.yml` | 위 표의 GitHub Actions (`code-style`, `unity-build-test`, Gemini 리뷰) |
| `.github/pull_request_template.md` | Team 전용 PR 양식 |

## 직접 하는 일

설치 스크립트가 대신할 수 없는 단계다.

1. Rider에서 `Ctrl + Esc`로 Claude Code를 열고 로그인, 폴더 신뢰, `manual mode` 확인
2. Claude Code를 다시 열고 `/mcp`에서 `unity-editor-mcp` 연결 확인
3. Claude Code와 네임스페이스 사용 여부(규칙서 2.11)를 정해 `CLAUDE.md`, `AGENTS.md`의 규칙서 예외에 적음. 최상위 폴더가 `번호_이름` 형식이면 1.19 예외도 적음

## 주의사항

### 공통

- 실행 위치는 프로젝트 루트(`Assets`가 있는 폴더)다. 상위 폴더가 이미 Git 저장소면 중단한다.
- .NET은 Runtime이 아니라 SDK를 설치한다.
- Unity 에디터를 열어 둔 채 실행한다. Pipeline 패키지는 에디터가 불러와야 동작한다.
- 스크립트 폴더가 `Assets/01_Script`가 아니면 처음부터 `-ScriptDir`을 준다. 나중에 바꾸면 `-ScriptDir 새경로 -Force`로 다시 실행한다.
- `CLAUDE.md`는 지침만 적는다. "아직 없음", "현재 ~만 있다" 같은 상태는 금방 틀어지므로 적지 않는다.
- Clone한 직후에는 훅이 꺼져 있다. 반드시 `setup.bat`을 한 번 실행한다.
- 커밋 메시지는 `type: 설명` 다음에 빈 줄을 두고 이유 본문을 1줄 이상 쓴다. 예: 제목 `feat: 카피바라 클릭 구현`, 본문 `클릭 반응을 넣기 위해`
- 500줄을 넘은 `.cs` 파일은 더 늘리면 커밋이 막힌다. 예외는 사용자 승인 뒤 `// 줄 수 예외: 이유`를 적는다(규칙서 2.2).
- GitHub Code Style 검사 환경에는 Unity가 없어 Unity 타입의 var 규칙은 로컬 훅에서만 판정된다.
- 씬은 Force Text(YAML)로 저장한다. 바이너리 씬은 커밋이 막힌다.
- `git commit --no-verify`로 훅을 건너뛰지 않는다. 건너뛰어도 GitHub의 Code Style 검사에서 실패로 표시된다.
- Claude Code 로그인과 `/mcp` 연결 확인은 직접 한다.

### 개인용 (Personal)

- `GEMINI_API_KEY`가 없으면 Gemini 리뷰 작업이 실패로 표시된다. 코드 규칙 검사는 키 없이 동작한다.
- 리뷰는 검사 폴더의 `.cs`가 바뀐 Push마다 Gemini API를 한 번 부른다. 잦은 Push는 사용량을 늘린다. 작은 커밋은 모아서 Push한다.
- 리뷰 결과는 GitHub의 커밋 페이지 댓글과 Actions 요약에 있다.

### 팀용 (Team)

- GitHub 저장소 Settings > Branches에서 main에 PR 필수 규칙을 건다. 걸지 않으면 main에 바로 Push해 리뷰를 건너뛸 수 있다.
- 시크릿 `GEMINI_API_KEY`는 저장소 관리자가 한 번만 등록한다.
- 팀원은 Clone 뒤 같은 모드로 `setup.bat -Mode Team`을 실행한다. 모드를 빼면 개인용 Push 리뷰 파일이 생긴다.
- 초안(Draft) PR은 리뷰하지 않는다. Ready for review로 바꾸면 실행된다.
- 포크에서 보낸 PR에는 시크릿이 전달되지 않아 Gemini 리뷰가 동작하지 않는다.
