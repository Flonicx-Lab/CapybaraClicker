using System;

// results.json의 판정 하나. JsonUtility가 JSON 키와 같은 이름의 공개 필드로 쓴다.
[Serializable]
public sealed class VerificationResult
{
    public string id;
    // "pass" 또는 "fail".
    public string verdict;
    public string memo;
    public string time;
}
