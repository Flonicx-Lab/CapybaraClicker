#!/bin/bash
# 규칙제작방법.md를 세션에서 읽은 뒤에만 규칙, 스킬, 훅 파일을 쓰거나 고치게 하는 훅.
# mark: 규칙제작방법.md를 읽으면 세션 표시를 남긴다(PostToolUse Read). check: 표시가 없으면 대상 파일 쓰기를 막는다(PreToolUse Edit|Write).
# 대상: CLAUDE.md, AGENTS.md, .claude/skills, .claude/rules, .claude/hooks, ~/.agents 아래의 파일.

input=$(cat)
file_path=$(printf '%s' "$input" | grep -oE '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed -E 's#\\+#/#g')
session_id=$(printf '%s' "$input" | grep -oE '"session_id"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed -E 's/.*"([^"]*)"$/\1/')
marker_dir="${TEMP:-/tmp}/claude-rule-guide-read"
marker="$marker_dir/${session_id:-unknown}"

case "$1" in
    mark)
        if printf '%s' "$file_path" | grep -qF '규칙제작방법.md"'; then
            mkdir -p "$marker_dir" && : > "$marker"
        fi
        ;;
    check)
        if ! printf '%s' "$file_path" | grep -qE '(/CLAUDE\.md|/AGENTS\.md|/\.claude/(skills|rules|hooks)/|/\.agents/)[^"]*"$|/(CLAUDE|AGENTS)\.md"$'; then
            exit 0
        fi
        if [ -e "$marker" ]; then
            exit 0
        fi
        echo "규칙, 스킬, 훅을 쓰거나 고치기 전에 ~/.agents/규칙제작방법.md를 Read 도구로 먼저 읽는다. Bash로 읽으면 인정되지 않는다. 읽은 뒤 다시 시도한다." >&2
        exit 2
        ;;
esac

exit 0
