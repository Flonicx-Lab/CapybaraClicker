using System.Threading;
using UnityEngine;

// 인스펙터에 연결한 보상 표 SO에서 출석 보상을 꺼낸다.
public class TableAttendanceRewardRepository : IAttendanceRewardRepository
{
    private readonly AttendanceRewardTableSO _table;

    public TableAttendanceRewardRepository(AttendanceRewardTableSO table)
    {
        _table = table;
    }

    public Awaitable<Currency[]> LoadAsync(CancellationToken cancellationToken)
    {
        _table.Validate();
        var rewards = new Currency[_table.Specs.Count];
        for (int i = 0; i < rewards.Length; i++)
        {
            rewards[i] = _table.Specs[i].Reward;
        }

        // 서버 저장소와 같은 반환 형식을 맞추려고 이미 끝난 결과를 돌려준다.
        var completionSource = new AwaitableCompletionSource<Currency[]>();
        completionSource.SetResult(rewards);
        return completionSource.Awaitable;
    }
}
