# 로그인 키보드 이동

- UI_Login에서 Input System으로 Tab과 Shift를 읽어 이메일, 비밀번호, 로그인 버튼을 정순 또는 역순으로 순환한다.
- 비활성·숨김 항목을 건너뛰고 로그인 처리 중이거나 로그인 패널이 숨겨져 있으면 이동하지 않는다.
- TMP 입력 처리 이후 포커스를 바꾸도록 LateUpdate에서 이동한다. 입력 칸을 선택하면 ActivateInputField로 편집을 활성화한다.
- Unity Console에서 컴파일 오류 0개를 확인했다. PlayerDataManager.Awake의 기존 CS0114 경고는 별도 파일에 남아 있다.
- 포커스 자동 검증 명령은 Unity 도구의 System.Reflection 사용 제한으로 실행되지 않았다. 실제 키 입력과 Play 검증은 수행하지 않았다.

## 후속 Play 검증에서 키 이동은 통과했고 서버 데이터 문제를 재현했다

- 실제 LoginScene에서 가상 Keyboard에 Tab과 Shift+Tab 입력 이벤트를 넣었다. 이메일, 비밀번호, 로그인 버튼의 정순 3회와 역순 3회가 통과했다. 검증 후 가상 장치를 제거했다.
- LoginScene의 PlayerDataManager.Instance는 null이었다. 실제 로그인 버튼을 실행한 뒤 계정 인증은 성공했지만 LoginScene에 남았다.
- 규정된 VerifyGameEntry.EnterFresh를 통해 SignInAndLoadGame으로 게임에 진입하면 PlayerDataManager는 있지만 CurrencyRepository가 null이다. 검증 진입 함수에도 플레이어 데이터 로드가 빠져 있다.
- PlayerData에 Gold 12345와 ClickFlat 레벨 3을 넣고 현재 JsonUtility 경로로 직렬화한 결과는 빈 객체였다. 역직렬화 후 두 사전의 항목 수는 모두 0이었다. 저장 성공 응답만으로 데이터 보존을 판정할 수 없다.
- 로컬 서버 OpenAPI와 GET /player는 응답했다. 플레이어 데이터 원본을 임시 파일로 보관했고 검증 중 서버 데이터가 원본과 같은 것을 확인했다. 서버 플레이어 데이터는 수정하지 않았다.
- Play를 종료하고 VerifyGameEntry.DeleteVerifyData로 로컬 검증 저장값을 지웠다. 원래 GameScene으로 돌아왔다. 서버 검증 계정은 삭제 API가 없어 남아 있다.

## 후속 수정 뒤 실제 로그인과 서버 복원이 통과했다

- PlayerDataManager를 LoginScene 루트로 옮기고 데이터 로드 후 게임에 들어가도록 교정했다. 서버 데이터 배열을 직렬화하도록 변경했다.
- 새 Play에서 실제 로그인 버튼으로 GameScene 진입을 확인했다. 이전 실행에서 저장한 골드 12365, 젬 67, 업그레이드 5종 레벨 1이 정확히 복원됐다. 상세 근거는 ../repository/process-notes.md에 기록했다.
