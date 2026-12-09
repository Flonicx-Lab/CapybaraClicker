#!/bin/bash
# 코드스타일 요약을 세션에서 읽은 뒤에만 .cs를 쓰거나 고치게 하는 훅.
# mark: 요약을 읽으면 세션 표시를 남긴다(PostToolUse Read). check: 표시가 없으면 .cs 쓰기를 막는다(PreToolUse Edit|Write).

input=$(cat)
file_path=$(printf '%s' "$input" | grep -oE '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1)
session_id=$(printf '%s' "$input" | grep -oE '"session_id"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed -E 's/.*"([^"]*)"$/\1/')
marker_dir="${TEMP:-/tmp}/claude-style-read"
marker="$marker_dir/${session_id:-unknown}"

case "$1" in
    mark)
        if printf '%s' "$file_path" | grep -qF '코드스타일_요약.md"'; then
            mkdir -p "$marker_dir" && : > "$marker"
        fi
        ;;
    check)
        if ! printf '%s' "$file_path" | grep -qE '\.cs"$'; then
            exit 0
        fi
        if [ -e "$marker" ]; then
            exit 0
        fi
        echo "코드를 쓰거나 고치기 전에 Docs/코드스타일_요약.md를 먼저 읽는다. 읽은 뒤 다시 시도한다." >&2
        exit 2
        ;;
esac

exit 0
