#Requires -Version 5.1
<#
.SYNOPSIS
    Unity 프로젝트에 Claude Code · Git · Husky.Net 하네스를 설치한다.

.DESCRIPTION
    1. 사전 점검: Unity 프로젝트 루트, git, .NET SDK
    2. Claude Code CLI 확인(없으면 설치)
    3. 규칙 · 검사 파일 생성(.gitignore, .gitattributes, .editorconfig, Tools/Lint, .husky, CLAUDE.md, AGENTS.md, GEMINI.md,
       Docs/코드스타일_규칙서.md, Docs/코드스타일_요약.md, .claude/settings.json, .claude/hooks)
       GitHub Actions 생성
         Personal: Push마다 코드 규칙 검사 + Gemini 리뷰(커밋 댓글)
         Team    : Push·PR 코드 규칙 검사 + Gemini PR 리뷰(PR 댓글) + PR 템플릿
    4. Git 저장소 준비(git init -b main)
    5. Husky.Net 설치와 core.hooksPath 연결
    6. Unity CLI 확인, Pipeline 패키지 추가, Claude Code에 unity-editor-mcp 등록
    7. 검증: Unity 참조, 코드 규칙 검사, commit-msg 훅 동작
    8. (-Publish) 첫 커밋, 비공개 GitHub 저장소 게시, GEMINI_API_KEY 시크릿 등록

    여러 번 실행해도 된다. 이미 있는 파일은 유지하고, .gitignore와 .gitattributes는 빠진 줄만 더한다.

.PARAMETER Mode
    Personal(기본) 또는 Team. GitHub Actions와 PR 템플릿 구성을 정한다.

.PARAMETER ScriptDir
    코드 규칙을 검사할 게임 스크립트 폴더. 프로젝트 루트 기준.

.PARAMETER Publish
    첫 커밋을 만들고 GitHub 비공개 저장소에 올린다. origin이 있으면 push만 한다.

.PARAMETER RepoName
    -Publish로 만들 GitHub 저장소 이름. 기본값은 프로젝트 폴더 이름.

.PARAMETER SkipUnity
    Unity CLI 단계를 건너뛴다.

.PARAMETER Force
    이미 있는 검사 · 훅 · 워크플로 파일을 템플릿으로 덮어쓴다.
    CLAUDE.md, AGENTS.md, GEMINI.md는 직접 고친 내용을 지키기 위해 덮어쓰지 않는다.

.EXAMPLE
    setup.bat
    setup.bat -Publish
    setup.bat -Mode Team -Publish
    setup.bat -ScriptDir "Assets/02_Scripts" -Publish -RepoName my-game
#>
[CmdletBinding()]
param(
    [ValidateSet('Personal', 'Team')]
    [string]$Mode = 'Personal',
    [string]$ScriptDir = 'Assets/01_Script',
    [switch]$Publish,
    [string]$RepoName,
    [switch]$SkipUnity,
    [switch]$Force
)

$ErrorActionPreference = 'Continue'
try { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8 } catch { }

# ---------------------------------------------------------------
# 경로와 공용 함수
# ---------------------------------------------------------------
$KitRoot = $PSScriptRoot
$TemplateRoot = Join-Path $KitRoot 'templates'
$ProjectRoot = (Resolve-Path (Join-Path $KitRoot '..\..')).Path.TrimEnd('\')
Set-Location -LiteralPath $ProjectRoot

$ScriptDir = $ScriptDir.Replace('\', '/').Trim('/')
if (-not $RepoName) { $RepoName = Split-Path $ProjectRoot -Leaf }

$Utf8NoBom = New-Object System.Text.UTF8Encoding($false)
$Warnings = New-Object System.Collections.Generic.List[string]
# commit-msg 훅은 제목 다음 빈 줄과 이유 본문 1줄 이상을 요구한다.
$SetupCommitMessage = "chore: 프로젝트 셋업과 규칙 추가`n`n코드 규칙, 커밋 검사, AI 지침을 처음부터 적용하기 위해 하네스를 설치한다.`n"

function Write-Step([string]$Number, [string]$Text) {
    Write-Host ''
    Write-Host "[$Number] $Text" -ForegroundColor Cyan
}
function Write-Ok([string]$Text) { Write-Host "  OK  $Text" -ForegroundColor Green }
function Write-Skip([string]$Text) { Write-Host "  --  $Text" -ForegroundColor DarkGray }
function Add-Warning([string]$Text) {
    $Warnings.Add($Text)
    Write-Host "  !!  $Text" -ForegroundColor Yellow
}
function Stop-Setup([string]$Text) {
    Write-Host ''
    Write-Host "[중단] $Text" -ForegroundColor Red
    exit 1
}
function Test-Command([string]$Name) {
    return [bool](Get-Command $Name -ErrorAction SilentlyContinue)
}
function Invoke-Checked([string]$File, [string[]]$Arguments, [string]$What) {
    & $File @Arguments
    if ($LASTEXITCODE -ne 0) { Stop-Setup "$What 실패 (종료 코드 $LASTEXITCODE)" }
}
function Add-UserPath([string]$Path) {
    if ((Test-Path -LiteralPath $Path) -and ($env:PATH -notlike "*$Path*")) {
        $env:PATH = "$env:PATH;$Path"
    }
}
function Invoke-Installer([string]$Url) {
    # 설치 스크립트가 exit를 호출해도 이 스크립트가 끝나지 않도록 별도 프로세스에서 실행한다.
    & powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -Command "irm $Url | iex"
    return ($LASTEXITCODE -eq 0)
}

# 템플릿을 읽어 {{SCRIPT_DIR}}을 바꾸고 줄바꿈을 LF로 맞춘다.
function Get-Template([string]$Name) {
    $path = Join-Path $TemplateRoot $Name
    $text = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
    $text = $text.Replace('{{SCRIPT_DIR}}', $ScriptDir).Replace("`r`n", "`n")
    if (-not $text.EndsWith("`n")) { $text += "`n" }
    return $text
}
function Write-ProjectFile([string]$Relative, [string]$Text) {
    $full = Join-Path $ProjectRoot $Relative
    $dir = Split-Path $full -Parent
    if (-not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($full, $Text, $Utf8NoBom)
}

# 파일이 없을 때만 만든다. -Force면 덮어쓴다. -Keep 파일은 -Force여도 유지한다.
function Install-Template([string]$Name, [string]$Relative, [switch]$Keep) {
    $full = Join-Path $ProjectRoot $Relative
    if ((Test-Path -LiteralPath $full) -and ($Keep -or -not $Force)) {
        Write-Skip "$Relative 이미 있음, 유지"
        return
    }
    Write-ProjectFile $Relative (Get-Template $Name)
    Write-Ok $Relative
}

# 파일이 있으면 빠진 줄만 끝에 더한다. 주석 줄은 비교하지 않는다.
function Merge-Template([string]$Name, [string]$Relative) {
    $full = Join-Path $ProjectRoot $Relative
    $template = Get-Template $Name
    if (-not (Test-Path -LiteralPath $full)) {
        Write-ProjectFile $Relative $template
        Write-Ok "$Relative 생성"
        return
    }
    $current = [System.IO.File]::ReadAllText($full, [System.Text.Encoding]::UTF8)
    $existing = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::Ordinal)
    foreach ($line in ($current -split "`r?`n")) { [void]$existing.Add($line.Trim()) }

    $missing = New-Object System.Collections.Generic.List[string]
    foreach ($line in ($template -split "`n")) {
        $trimmed = $line.Trim()
        if ($trimmed -and -not $trimmed.StartsWith('#') -and -not $existing.Contains($trimmed)) {
            $missing.Add($trimmed)
        }
    }
    if ($missing.Count -eq 0) {
        Write-Skip "$Relative 필요한 줄이 모두 있음"
        return
    }
    $newLine = if ($current.Contains("`r`n")) { "`r`n" } else { "`n" }
    $append = ''
    if ($current.Length -gt 0 -and -not $current.EndsWith("`n")) { $append += $newLine }
    $append += $newLine + '# ProjectSetup에서 추가' + $newLine + ($missing -join $newLine) + $newLine
    [System.IO.File]::AppendAllText($full, $append, $Utf8NoBom)
    Write-Ok "$Relative 에 $($missing.Count)줄 추가"
}

Write-Host '=================================================='
Write-Host ' Unity 프로젝트 하네스 설치 (Claude Code · Git · Husky)'
Write-Host '=================================================='
Write-Host "프로젝트 루트 : $ProjectRoot"
Write-Host "검사 폴더     : $ScriptDir"
Write-Host "모드          : $Mode"

# ---------------------------------------------------------------
# 1. 사전 점검
# ---------------------------------------------------------------
Write-Step '1/8' '사전 점검'
if (-not (Test-Path -LiteralPath (Join-Path $ProjectRoot 'Assets')) -or
    -not (Test-Path -LiteralPath (Join-Path $ProjectRoot 'ProjectSettings'))) {
    Stop-Setup "Unity 프로젝트 루트가 아닙니다. Assets와 ProjectSettings가 있는 폴더에 Tools/ProjectSetup을 두세요."
}
if (-not (Test-Path -LiteralPath $TemplateRoot)) { Stop-Setup "템플릿 폴더가 없습니다: $TemplateRoot" }
if (-not (Test-Command 'git')) { Stop-Setup 'git을 찾지 못했습니다. Git을 설치하고 터미널을 다시 연 뒤 실행하세요.' }
Write-Ok (& git --version)
if (-not (Test-Command 'dotnet')) { Stop-Setup 'dotnet을 찾지 못했습니다. .NET SDK를 설치하고 터미널을 다시 연 뒤 실행하세요.' }
$sdks = & dotnet --list-sdks
if (-not $sdks) { Stop-Setup '.NET SDK가 없습니다. Runtime이 아니라 SDK를 설치하세요.' }
Write-Ok ".NET SDK $(& dotnet --version)"

# ---------------------------------------------------------------
# 2. Claude Code
# ---------------------------------------------------------------
Write-Step '2/8' 'Claude Code CLI'
Add-UserPath (Join-Path $env:USERPROFILE '.local\bin')
if (-not (Test-Command 'claude')) {
    Write-Host '  Claude Code 설치: irm https://claude.ai/install.ps1 | iex'
    [void](Invoke-Installer 'https://claude.ai/install.ps1')
    Add-UserPath (Join-Path $env:USERPROFILE '.local\bin')
}
if (Test-Command 'claude') {
    Write-Ok "claude $(& claude --version)"
} else {
    Add-Warning 'claude를 찾지 못했습니다. 터미널을 다시 열고 claude --version을 확인하세요.'
}

# ---------------------------------------------------------------
# 3. 규칙 · 검사 파일
# ---------------------------------------------------------------
Write-Step '3/8' '규칙 · 검사 파일'
Merge-Template   'gitignore.txt'              '.gitignore'
Merge-Template   'gitattributes.txt'          '.gitattributes'
Install-Template 'editorconfig.txt'           '.editorconfig'
Install-Template 'Lint.csproj.txt'            'Tools/Lint/Lint.csproj'
Install-Template 'dotnet-tools.json.txt'      '.config/dotnet-tools.json'
Install-Template 'husky/pre-commit'           '.husky/pre-commit'
Install-Template 'husky/commit-msg'           '.husky/commit-msg'
Install-Template 'husky/task-runner.json'     '.husky/task-runner.json'
Install-Template 'CLAUDE.md.txt'              'CLAUDE.md' -Keep
Install-Template 'AGENTS.md.txt'              'AGENTS.md' -Keep
Install-Template 'GEMINI.md.txt'              'GEMINI.md' -Keep
Install-Template 'docs/코드스타일_규칙서.md'  'Docs/코드스타일_규칙서.md' -Keep
Install-Template 'docs/코드스타일_요약.md'    'Docs/코드스타일_요약.md' -Keep
Install-Template 'claude/hooks/require-style-read.sh' '.claude/hooks/require-style-read.sh'
Install-Template 'claude/settings.json'       '.claude/settings.json' -Keep
# 표준 Assets 폴더 및 단위·통합 테스트 어셈블리 뼈대
$standardAssetDirs = @(
    '01_Scenes', '02_Scripts', '03_Prefabs', '04_Sprites', '05_Animations',
    '06_Audio', '07_Fonts', '08_Settings', '09_Textures', '10_Materials',
    '11_Data', '12_Models', '13_Shaders', '14_VFX', '99_Imports'
)
foreach ($subDir in $standardAssetDirs) {
    $targetDir = Join-Path $ProjectRoot "Assets/$subDir"
    if (-not (Test-Path -LiteralPath $targetDir)) {
        New-Item -ItemType Directory -Path $targetDir -Force | Out-Null
        Write-Ok "Assets/$subDir"
    }
}
Install-Template 'tests/EditMode.asmdef.txt' 'Assets/Tests/EditMode/Game.Tests.EditMode.asmdef' -Keep
Install-Template 'tests/PlayMode.asmdef.txt' 'Assets/Tests/PlayMode/Game.Tests.PlayMode.asmdef' -Keep
# 에디터 도구: templates/editor 아래 구조 그대로 <검사 폴더>/Editor에 둔다.
$editorTemplateRoot = Join-Path $TemplateRoot 'editor'
foreach ($file in Get-ChildItem -LiteralPath $editorTemplateRoot -Recurse -File -Filter '*.cs.txt') {
    $name = $file.FullName.Substring($TemplateRoot.Length + 1).Replace('\', '/')
    $relative = $name.Substring('editor/'.Length) -replace '\.txt$', ''
    Install-Template $name "$ScriptDir/Editor/$relative" -Keep
}
Install-Template 'github/workflows/code-style.yml' '.github/workflows/code-style.yml'
Install-Template 'github/workflows/unity-build-test.yml' '.github/workflows/unity-build-test.yml'
if ($Mode -eq 'Team') {
    Install-Template 'github/workflows/gemini-pr-review.yml' '.github/workflows/gemini-pr-review.yml'
    Install-Template 'github/pull_request_template.md'      '.github/pull_request_template.md'
    if (Test-Path -LiteralPath (Join-Path $ProjectRoot '.github/workflows/gemini-push-review.yml')) {
        Add-Warning 'Team 모드인데 .github/workflows/gemini-push-review.yml이 있습니다. Push 리뷰가 필요 없으면 지우세요.'
    }
} else {
    Install-Template 'github/workflows/gemini-push-review.yml' '.github/workflows/gemini-push-review.yml'
}

# ---------------------------------------------------------------
# 4. Git 저장소
# ---------------------------------------------------------------
Write-Step '4/8' 'Git 저장소'
$top = & git rev-parse --show-toplevel 2>$null
if ($LASTEXITCODE -ne 0 -or -not $top) {
    Invoke-Checked 'git' @('init', '-b', 'main') 'git init'
    Write-Ok 'git init -b main'
} else {
    $topFull = [System.IO.Path]::GetFullPath($top).TrimEnd('\')
    if ($topFull -ne $ProjectRoot) {
        Stop-Setup "상위 폴더가 이미 Git 저장소입니다: $topFull. Unity 프로젝트 루트를 저장소로 쓰세요."
    }
    Write-Skip '이미 Git 저장소'
}

# ---------------------------------------------------------------
# 5. Husky.Net
# ---------------------------------------------------------------
Write-Step '5/8' 'Husky.Net 훅 연결'
Invoke-Checked 'dotnet' @('tool', 'restore') 'dotnet tool restore'
Invoke-Checked 'dotnet' @('husky', 'install') 'dotnet husky install'
$hooksPath = & git config --local --get core.hooksPath
if ($hooksPath -ne '.husky') { Stop-Setup "core.hooksPath가 .husky가 아닙니다: '$hooksPath'" }
Write-Ok 'core.hooksPath = .husky'

# ---------------------------------------------------------------
# 6. Unity CLI와 MCP
# ---------------------------------------------------------------
Write-Step '6/8' 'Unity CLI · Pipeline · MCP'
if ($SkipUnity) {
    Write-Skip '-SkipUnity 지정'
} else {
    if (-not (Test-Command 'unity')) {
        Write-Host '  Unity CLI 설치: irm https://unity.com/install.ps1 | iex'
        [void](Invoke-Installer 'https://unity.com/install.ps1')
        Add-UserPath (Join-Path $env:USERPROFILE '.local\bin')
    }
    if (-not (Test-Command 'unity')) {
        Add-Warning 'unity 명령을 찾지 못했습니다. 터미널을 다시 열고 setup.bat을 다시 실행하세요.'
    } else {
        Write-Ok "unity $(& unity --version)"
        & unity pipeline install
        if ($LASTEXITCODE -ne 0) { Add-Warning 'unity pipeline install 실패. Unity 에디터를 연 뒤 다시 실행하세요.' }
        if (Test-Command 'claude') {
            & unity mcp configure claude-code
            if ($LASTEXITCODE -ne 0) { Add-Warning 'unity mcp configure claude-code 실패.' }
            else { Write-Ok 'unity-editor-mcp를 Claude Code 사용자 설정에 등록' }
        } else {
            Add-Warning 'claude가 없어 MCP 등록을 건너뜀.'
        }
    }
}

# ---------------------------------------------------------------
# 7. 검증
# ---------------------------------------------------------------
Write-Step '7/8' '검증'
# Unity 참조가 없으면 pre-commit 훅이 C# 커밋을 막는다. var 규칙을 Unity 타입에서 판정하려면 필요하다.
$hasUnityReferences = (& dotnet msbuild 'Tools/Lint/Lint.csproj' -getProperty:HasUnityReferences 2>$null | Out-String).Trim()
if ($hasUnityReferences -eq 'true') {
    Write-Ok 'Unity 참조 확인 (UnityEngine, Library/ScriptAssemblies)'
} else {
    Add-Warning 'Unity 참조를 찾지 못했습니다. 프로젝트 버전의 Unity를 Hub 기본 위치에 설치하고 프로젝트를 한 번 연 뒤 다시 실행하세요. 그 전에는 C# 커밋이 훅에서 막힙니다.'
}

& dotnet format 'Tools/Lint/Lint.csproj' --verify-no-changes --severity warn
if ($LASTEXITCODE -eq 0) {
    Write-Ok "코드 규칙 검사 통과 ($ScriptDir)"
} else {
    Add-Warning "$ScriptDir 에 규칙 위반이 있습니다. 위 출력을 보고 고치세요."
}

$gitExe = (Get-Command git).Source
$shCandidates = @(
    (Join-Path (Split-Path (Split-Path $gitExe -Parent) -Parent) 'bin\sh.exe'),
    "$env:ProgramFiles\Git\bin\sh.exe"
)
$sh = $shCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $sh) {
    Add-Warning 'Git의 sh.exe를 찾지 못해 commit-msg 훅 검증을 건너뜀.'
} else {
    $badMsg = [System.IO.Path]::GetTempFileName()
    $noBodyMsg = [System.IO.Path]::GetTempFileName()
    $goodMsg = [System.IO.Path]::GetTempFileName()
    [System.IO.File]::WriteAllText($badMsg, "Initial commit`n", $Utf8NoBom)
    [System.IO.File]::WriteAllText($noBodyMsg, "chore: 프로젝트 셋업과 규칙 추가`n", $Utf8NoBom)
    [System.IO.File]::WriteAllText($goodMsg, $SetupCommitMessage, $Utf8NoBom)
    & $sh '.husky/commit-msg' $badMsg.Replace('\', '/') | Out-Null
    $badCode = $LASTEXITCODE
    & $sh '.husky/commit-msg' $noBodyMsg.Replace('\', '/') | Out-Null
    $noBodyCode = $LASTEXITCODE
    & $sh '.husky/commit-msg' $goodMsg.Replace('\', '/') | Out-Null
    $goodCode = $LASTEXITCODE
    Remove-Item -LiteralPath $badMsg, $noBodyMsg, $goodMsg -ErrorAction SilentlyContinue
    if ($badCode -ne 0 -and $noBodyCode -ne 0 -and $goodCode -eq 0) {
        Write-Ok "commit-msg 훅: 형식 오류 차단, 본문 없는 메시지 차단, 'chore: ...' + 본문 통과"
    } else {
        Add-Warning "commit-msg 훅 결과가 예상과 다릅니다 (형식 오류 $badCode, 본문 없음 $noBodyCode, 올바른 메시지 $goodCode)."
    }
}

# ---------------------------------------------------------------
# 8. 첫 커밋과 GitHub 게시
# ---------------------------------------------------------------
Write-Step '8/8' '첫 커밋과 GitHub 게시'
if (-not $Publish) {
    Write-Skip '-Publish 미지정. 커밋과 게시는 직접 합니다.'
} else {
    if (-not (Test-Command 'gh')) { Stop-Setup 'gh를 찾지 못했습니다. GitHub CLI를 설치하고 gh auth login을 하세요.' }
    & gh auth status *> $null
    if ($LASTEXITCODE -ne 0) { Stop-Setup 'gh 로그인이 필요합니다. 터미널에서 gh auth login을 실행하세요.' }
    if (-not (& git config user.email)) { Stop-Setup 'git user.email이 없습니다. GitHub Desktop의 Git 설정이나 git config --global user.email로 정하세요.' }

    Invoke-Checked 'git' @('add', '-A') 'git add'
    & git diff --cached --quiet
    if ($LASTEXITCODE -ne 0) {
        $gitDir = (& git rev-parse --absolute-git-dir)
        $msgFile = Join-Path $gitDir 'SETUP_COMMIT_MSG'
        [System.IO.File]::WriteAllText($msgFile, $SetupCommitMessage, $Utf8NoBom)
        & git commit -F $msgFile
        $commitCode = $LASTEXITCODE
        Remove-Item -LiteralPath $msgFile -ErrorAction SilentlyContinue
        if ($commitCode -ne 0) { Stop-Setup '커밋이 훅에서 멈췄습니다. 위 출력의 위반을 고친 뒤 다시 실행하세요.' }
        Write-Ok '커밋: chore: 프로젝트 셋업과 규칙 추가'
    } else {
        Write-Skip '커밋할 변경 없음'
    }

    & git rev-parse --verify HEAD *> $null
    if ($LASTEXITCODE -ne 0) {
        Add-Warning '커밋이 없어 게시를 건너뜀.'
    } elseif ((& git remote) -contains 'origin') {
        Invoke-Checked 'git' @('push', '-u', 'origin', 'HEAD') 'git push'
        Write-Ok 'origin에 push'
    } else {
        Invoke-Checked 'gh' @('repo', 'create', $RepoName, '--private', '--source', '.', '--remote', 'origin', '--push') 'GitHub 비공개 저장소 생성'
        Write-Ok "비공개 저장소 $RepoName 게시"
    }

    # Gemini 리뷰에 쓰는 시크릿. 키는 gh가 화면에 보이지 않게 직접 입력받는다.
    if ((& git remote) -contains 'origin') {
        $secrets = & gh secret list 2>$null
        if ($secrets -match '^GEMINI_API_KEY\b') {
            Write-Skip 'GEMINI_API_KEY 시크릿 이미 있음'
        } else {
            $answer = Read-Host '  GEMINI_API_KEY 시크릿을 지금 등록할까요? (y/N)'
            if ($answer -match '^[yY]') {
                & gh secret set GEMINI_API_KEY
                if ($LASTEXITCODE -eq 0) { Write-Ok 'GEMINI_API_KEY 등록' }
                else { Add-Warning 'GEMINI_API_KEY 등록 실패. 나중에 gh secret set GEMINI_API_KEY를 실행하세요.' }
            } else {
                Add-Warning 'GEMINI_API_KEY가 없으면 Gemini 리뷰가 동작하지 않습니다. gh secret set GEMINI_API_KEY로 등록하세요.'
            }
        }
    }
}

# ---------------------------------------------------------------
# 결과
# ---------------------------------------------------------------
Write-Host ''
Write-Host '=================================================='
if ($Warnings.Count -eq 0) {
    Write-Host ' 완료' -ForegroundColor Green
} else {
    Write-Host " 완료 (확인할 항목 $($Warnings.Count)개)" -ForegroundColor Yellow
    foreach ($w in $Warnings) { Write-Host "  - $w" -ForegroundColor Yellow }
}
Write-Host '=================================================='
Write-Host '직접 할 일:'
Write-Host '  1. Rider에서 Ctrl + Esc로 Claude Code를 열고 로그인, 폴더 신뢰, manual mode 확인'
Write-Host '  2. Claude Code를 다시 열고 /mcp에서 unity-editor-mcp 연결 확인'
Write-Host '  3. Claude Code와 네임스페이스 사용 여부(규칙서 2.11)를 정해 CLAUDE.md·AGENTS.md의 규칙서 예외에 적음'
Write-Host '  4. 새로 Clone한 사람도 프로젝트 루트에서 setup.bat을 한 번 실행'
if ($Mode -eq 'Team') {
    Write-Host '  5. GitHub 저장소 Settings > Branches에서 main에 PR 필수 규칙을 걸면 PR 리뷰를 건너뛸 수 없음'
}
exit 0
