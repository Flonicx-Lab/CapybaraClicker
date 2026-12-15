using System;

// 서버 출석 보상 JSON의 일차별 보상 한 칸이다. JsonUtility가 JSON 키와 같은 이름의 공개 필드로 읽는다.
[Serializable]
public class AttendanceReward
{
    public int day;
    public string type;
    public int amount;
}
