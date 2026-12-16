using System.Threading;
using Cysharp.Threading.Tasks;

// 유효한 인증은 재사용하고 플레이어 로드를 끝내 게임 진입 조건을 만든다.
public class LoadLoginPlayerUseCase
{
    private readonly LogInOrRegisterUseCase _authentication = new();

    public async UniTask<AuthResult> ExecuteAsync(string email, string password, CancellationToken cancellationToken)
    {
        AccountManager account = AccountManager.Instance;
        if (!account.IsSignedIn || account.Email != email)
        {
            AuthResult result = await _authentication.Execute(email, password, cancellationToken);
            if (!result.IsSuccess)
            {
                return result;
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        await PlayerDataManager.Instance.LoadAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        return new AuthResult(true, null);
    }
}
