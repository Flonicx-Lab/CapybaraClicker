using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버의 CSV 표를 받아 게임이 쓰는 표 객체로 만든다.
public class ServerGameTableRepository : IGameTableRepository
{
    private const string TablePath = "/tables/game";

    public async UniTask<GameTables> LoadAsync(CancellationToken cancellationToken)
    {
        ServerResponse response = await ServerApi.GetAsync(TablePath, new ServerRequest(null, cancellationToken));
        if (!response.IsSuccess)
        {
            throw new ServerRequestException(response);
        }

        return GameTables.Parse(response.Body);
    }
}
