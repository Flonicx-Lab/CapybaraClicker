using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

// 서버에서 출석 보상표를 내려받아 일차순 보상으로 변환한다.
public class ServerAttendanceRewardRepository : IAttendanceRewardRepository
{
    private readonly string _url;

    public ServerAttendanceRewardRepository(string url)
    {
        _url = url;
    }

    public async Awaitable<Currency[]> LoadAsync(CancellationToken cancellationToken)
    {
        using var request = UnityWebRequest.Get(_url);
        using CancellationTokenRegistration registration = cancellationToken.Register(request.Abort);
        await request.SendWebRequest();
        cancellationToken.ThrowIfCancellationRequested();
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException("출석 보상 요청에 실패했습니다. 서버와 주소를 확인하세요. " + request.error);
        }

        return AttendanceJsonParser.Parse(request.downloadHandler.text);
    }
}
