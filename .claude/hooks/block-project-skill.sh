#!/bin/bash
# 스킬의 원본은 Orca가 관리하는 ~/.agents/skills 한 곳이므로, 프로젝트 .claude/skills 아래 쓰기를 막는다.
# PreToolUse Edit|Write에서 부른다.

input=$(cat)
file_path=$(printf '%s' "$input" | grep -oE '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -n 1 | sed -E 's#\\+#/#g; s#^"file_path"[[:space:]]*:[[:space:]]*"##; s#"$##')
project_dir=$(printf '%s' "${CLAUDE_PROJECT_DIR:-}" | sed -E 's#\\+#/#g')

if [ -n "$project_dir" ] && printf '%s' "$file_path" | grep -qiF "$project_dir/.claude/skills/"; then
    echo "스킬의 원본은 ~/.agents/skills 한 곳이다. 프로젝트 .claude/skills에는 만들거나 고치지 않는다. ~/.agents/skills에 만들고 ~/.claude/skills에 junction을 건다." >&2
    exit 2
fi

exit 0
