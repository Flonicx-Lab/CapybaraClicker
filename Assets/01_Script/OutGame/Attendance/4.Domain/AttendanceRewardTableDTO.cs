using System;
using System.Collections.Generic;

// 서버 출석 보상 JSON 전체다. JsonUtility가 JSON 키와 같은 이름의 공개 필드로 읽는다.
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceReward> rewards;
}
