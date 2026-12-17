using System.Threading;
using Cysharp.Threading.Tasks;

// 게임 표를 불러오는 방법을 정의한다.
public interface IGameTableRepository
{
    UniTask<GameTables> LoadAsync(CancellationToken cancellationToken);
}
