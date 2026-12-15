using UnityEngine;

// 서버에서 출석 보상표를 받아 로그로 확인하는 테스트
public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");
        if (response.IsSuccess)
        {
            Debug.Log("성공");
        }
        else
        {
            Debug.Log("실패");
        }

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
        foreach (AttendanceReward reward in table.rewards)
        {
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}