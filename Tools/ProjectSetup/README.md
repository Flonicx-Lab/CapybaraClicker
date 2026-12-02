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
| `setup.bat -Force` | 이미 있는 규칙·훅 파일을 템플릿으로 덮어쓴다 |

여러 번 실행해도 된다. 이미 있는 파일은 유지하고, `.gitignore`와 `.gitattributes`는 빠진 줄만 더한다. 새로 Clone한 팀원도 한 번 실행한다.

## 개인용과 팀용

| 항목 | Personal | Team |
| --- | --- | --- |
| 코드 규칙 검사 `code-style.yml` | Push마다 | Push와 PR마다 |
| Gemini 리뷰 | `gemini-push-review.yml`: Push마다, 커밋 댓글 | `gemini-pr-review.yml`: PR마다, PR 댓글 |
| PR 템플릿 `pull_request_template.md` | 없음 | 있음 |

Gemini 리뷰는 저장소 시크릿 `GEMINI_API_KEY`가 있어야 동작한다. 리뷰 기준은 `GEMINI.md`이고, 코드 규칙은 `CLAUDE.md`를 불러와 쓴다.

## 미리 필요한 것

- Git, .NET SDK(Runtime 아님)
- `-Publish`를 쓸 때: GitHub CLI 로그인(`gh auth login`)
- Unity 단계: 프로젝트를 Unity 에디터로 열어 둔 상태

## 만드는 파일

| 파일 | 역할 |
| --- | --- |
| `.gitignore`, `.gitattributes` | Unity 생성 파일 제외, 줄바꿈 정리 |
| `.editorconfig` | 코드 규칙 기준 |
| `Tools/Lint/Lint.csproj` | 검사 대상을 게임 스크립트 폴더로 제한 |
| `.config/dotnet-tools.json` | Husky.Net 버전 고정 |
| `.husky/pre-commit` | 바이너리 씬 차단, 코드 규칙 검사 |
| `.husky/commit-msg` | `type: 설명` 형식 검사 |
| `CLAUDE.md` | 공통 규칙. 프로젝트 절은 `/init`으로 더한다 |
| `AGENTS.md` | Codex · Antigravity가 `CLAUDE.md`를 읽게 하는 안내 |
| `GEMINI.md` | Gemini 리뷰 지침. `CLAUDE.md`를 불러온다 |
| `.github/workflows/*.yml` | 위 표의 GitHub Actions |
| `.github/pull_request_template.md` | Team 전용 PR 양식 |

## 직접 하는 일

설치 스크립트가 대신할 수 없는 단계다.

1. Rider에서 `Ctrl + Esc`로 Claude Code를 열고 로그인, 폴더 신뢰, `manual mode` 확인
2. Claude Code에서 `/init`으로 `CLAUDE.md`에 게임 · 범위 · 용어 · 파일 자리 절을 더함
3. Claude Code를 다시 열고 `/mcp`에서 `unity-editor-mcp` 연결 확인
