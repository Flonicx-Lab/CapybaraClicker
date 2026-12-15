using System.Threading;
using UnityEngine;

// 출석 일차별 보상표를 불러오는 방법을 정의한다.
public interface IAttendanceRewardRepository
{
    Awaitable<Currency[]> LoadAsync(CancellationToken cancellationToken);
}
