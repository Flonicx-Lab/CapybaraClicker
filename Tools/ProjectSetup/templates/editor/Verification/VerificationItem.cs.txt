using System;

// checklist.json의 검증 항목 하나. JsonUtility가 JSON 키와 같은 이름의 공개 필드로 읽는다.
[Serializable]
public sealed class VerificationItem
{
    public string id;
    public string title;
    // 사령관이 무엇을 보고 판정하는지. 줄바꿈은 \n.
    public string check;
    // 시작 씬 경로. 비우면 지금 열린 씬에서 시작한다.
    public string scene;
    // Play 시작 뒤 실행할 사전 준비 이름. VerifySetupAttribute의 이름이다. 비우면 없음.
    public string setup;
}
