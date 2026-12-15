# Calculate 비동기 교정

사령관의 학습 흐름을 유지하기 위해 아래 교정 코드는 철회하고, 사령관이 작성했던 Task<string> 버전으로 복원했다. 입력 참조를 다시 연결한 씬은 유지하며 TaskScene과 TaskTest 코드는 수정하지 않는다.

- 입력 필드 이름 변경으로 씬에 저장된 참조가 끊겼다. FormerlySerializedAs로 이전 필드명의 참조를 복원한다.
- Start에서 한 번 등록하고 같은 UnityAction을 보관해 OnDestroy에서 해당 리스너만 해제한다.
- int.TryParse로 입력 오류를 표시하고 0으로 나누는 요청은 보내지 않는다.
- async/await 흐름은 유지하되 프로젝트 규칙의 Awaitable과 캐시한 destroyCancellationToken을 사용한다.
- 요청 중 중복 호출과 버튼 입력을 차단하며, 실패 시 안내를 표시하고 버튼을 복원한다.
- using으로 요청을 해제하고 파괴 시 대기를 취소한 뒤 진행 중 요청을 Abort한다.
