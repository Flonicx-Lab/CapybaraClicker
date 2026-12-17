using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버가 확정한 계정의 플레이어 상태를 읽고 가장 최신 것을 보관한다.
public class PlayerDataRepository
{
    private const string PlayerPath = "/player";

    private readonly ServerRequest _context;
    private readonly string _email;

    public PlayerDataRepository(ServerRequest context = null, string email = null)
    {
        _context = context;
        _email = email;
    }

    public PlayerData Data { get; private set; } = new();
    public long Revision { get; private set; }
    public PlayerLoadResponse LastLoad { get; private set; }

    // 늦게 도착한 옛 응답이 새 상태를 덮어쓰지 않게 버전이 같거나 높을 때만 받는다.
    public bool TryApply(PlayerLoadResponse response)
    {
        if (LastLoad != null && response.Revision < Revision)
        {
            return false;
        }

        Data = response.PlayerData;
        Revision = response.Revision;
        LastLoad = response;
        return true;
    }

    public async UniTask<PlayerLoadResponse> ReadAsync(CancellationToken cancellationToken)
    {
        var context = new ServerRequest(_context?.AccessToken, cancellationToken);
        ServerResponse response = await ServerApi.GetAsync(PlayerPath, context);
        if (!response.IsSuccess)
        {
            throw new ServerRequestException(response);
        }

        PlayerLoadResponse snapshot = JsonUtility.FromJson<PlayerLoadResponse>(response.Body);
        if (snapshot == null)
        {
            throw new InvalidOperationException("서버 플레이어 데이터가 비어 있습니다.");
        }

        snapshot.Validate(_email);
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot;
    }
}
