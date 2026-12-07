#!/bin/bash
# 4.Domain 변경이 있을 때만 컴파일과 EditMode 테스트를 돌려, 실패하면 종료 코드 2로 알리는 Stop 훅.

cd "$(dirname "$0")/../.." || exit 0

# 재진입이면 같은 실패로 계속 막히지 않도록 바로 끝낸다.
if grep -qE '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 커밋하지 않은 변경에 4.Domain 파일이 없으면 끝낸다.
if ! git status --porcelain -uall | grep -qE 'Assets/01_Script/.*4\.Domain/'; then
    exit 0
fi

REMINDER="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다"

compile_output=$(unity recompile --no-banner 2>&1)
compile_exit=$?
# 컴파일 오류는 표의 첫 칸이 소문자 error인 줄이다. "Error:"로 시작하는 줄은 CLI 자체의 실패다.
compile_errors=$(printf '%s\n' "$compile_output" | grep -P '^error\t')
if [ -n "$compile_errors" ]; then
    {
        echo "컴파일 오류가 있다."
        printf '%s\n' "$compile_errors"
        echo "$REMINDER"
    } >&2
    exit 2
fi

if [ "$compile_exit" -ne 0 ]; then
    {
        echo "컴파일을 실행하지 못했다. 에디터가 가져오는 중이거나 연결되지 않았을 수 있다."
        printf '%s\n' "$compile_output"
        echo "$REMINDER"
    } >&2
    exit 2
fi

test_output=$(unity command test run --mode editor --result-only --no-banner 2>&1)
test_exit=$?

# 실패 항목의 이름과 메시지를 JSON에서 뽑는다. 필드 순서는 fullName, status, duration, message다.
failures=$(printf '%s\n' "$test_output" | awk '
    /"fullName"/ { name = $0; sub(/.*"fullName": *"/, "", name); sub(/",?$/, "", name) }
    /"status"/ { status = $0; sub(/.*"status": *"/, "", status); sub(/".*/, "", status) }
    /"message"/ {
        if (status != "Passed") {
            message = $0; sub(/.*"message": */, "", message); sub(/,$/, "", message)
            print "- " name " [" status "]: " message
        }
    }')

if [ -n "$failures" ]; then
    {
        echo "실패한 테스트가 있다."
        printf '%s\n' "$failures"
        echo "$REMINDER"
    } >&2
    exit 2
fi

# 실패한 테스트가 있으면 CLI는 JSON 배열 대신 오류 메시지 한 줄에 "Tests Failed: ..."로 담아 보낸다.
failed_summary=$(printf '%s\n' "$test_output" | grep -oE 'Tests Failed:[^"]*')
if [ -n "$failed_summary" ]; then
    {
        echo "실패한 테스트가 있다."
        echo "$failed_summary"
        echo "$REMINDER"
    } >&2
    exit 2
fi

# 실패한 테스트 없이 비정상 종료했으면 테스트가 돌지 않은 것(연결 실패 등)이므로 출력 그대로 알린다.
if [ "$test_exit" -ne 0 ]; then
    {
        echo "테스트를 실행하지 못했다."
        printf '%s\n' "$test_output"
        echo "$REMINDER"
    } >&2
    exit 2
fi

exit 0
