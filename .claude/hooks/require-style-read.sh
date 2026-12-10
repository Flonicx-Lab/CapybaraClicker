#!/bin/bash
# 코드스타일 요약과 .editorconfig를 세션에서 읽은 뒤에만 .cs를 쓰거나 고치게 하는 훅.
# mark: 둘 중 읽은 파일의 세션 표시를 남긴다(PostToolUse Read). check: 표시가 모두 없으면 .cs 쓰기를 막는다(PreToolUse Edit|Write).
# .editorconfig는 dotnet format이 검사하는 이름 규칙의 원본이라 요약만으로는 위반을 막을 수 없다.

input=$(cat)
file_path=$(printf '%s' "$input" | grep -oE '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1)
session_id=$(printf '%s' "$input" | grep -oE '"session_id"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed -E 's/.*"([^"]*)"$/\1/')
marker_dir="${TEMP:-/tmp}/claude-style-read"
style_marker="$marker_dir/${session_id:-unknown}"
editorconfig_marker="$marker_dir/${session_id:-unknown}.editorconfig"

case "$1" in
    mark)
        if printf '%s' "$file_path" | grep -qF '코드스타일_요약.md"'; then
            mkdir -p "$marker_dir" && : > "$style_marker"
        fi
        if printf '%s' "$file_path" | grep -qF '.editorconfig"'; then
            mkdir -p "$marker_dir" && : > "$editorconfig_marker"
        fi
        ;;
    check)
        if ! printf '%s' "$file_path" | grep -qE '\.cs"$'; then
            exit 0
        fi
        if [ -e "$style_marker" ] && [ -e "$editorconfig_marker" ]; then
            exit 0
        fi
        if [ ! -e "$style_marker" ]; then
            echo "코드를 쓰거나 고치기 전에 Docs/코드스타일_요약.md를 Read 도구로 먼저 읽는다. Bash로 읽으면 인정되지 않는다. 읽은 뒤 다시 시도한다." >&2
        fi
        if [ ! -e "$editorconfig_marker" ]; then
            echo "코드를 쓰거나 고치기 전에 루트의 .editorconfig를 Read 도구로 먼저 읽는다. 이름 규칙(s_ 접두사 등)이 있고 dotnet format이 검사한다. 읽은 뒤 다시 시도한다." >&2
        fi
        exit 2
        ;;
esac

exit 0
