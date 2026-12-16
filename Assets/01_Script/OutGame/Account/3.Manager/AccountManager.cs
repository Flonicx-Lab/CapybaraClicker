using System;
using System.Threading;
using Cysharp.Threading.Tasks;

// 인증한 계정과 토큰을 보관하고 세션 변경을 알린다.
public class AccountManager : SingletonBehaviour<AccountManager>
{
    private IAuthService _authService;
    private int _authenticationVersion;

    public event Action OnSessionChanged;

    public string Email { get; private set; }
    public string AccessToken { get; private set; }
    public bool IsSignedIn => Email != null;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
        _authService = new ServerAuthService();
    }

    public UniTask<AuthResult> LogIn(Account account, CancellationToken cancellationToken = default)
    {
        return AuthenticateAsync(account, false, cancellationToken);
    }

    public UniTask<AuthResult> Register(Account account, CancellationToken cancellationToken = default)
    {
        return AuthenticateAsync(account, true, cancellationToken);
    }

    public void LogOut()
    {
        if (!string.IsNullOrEmpty(AccessToken))
        {
            ServerApi.PostAsync("/auth/logout", "{}", new ServerRequest(AccessToken, default)).Forget();
        }

        _authenticationVersion++;
        _authService.LogOut();
        Email = null;
        AccessToken = null;
        OnSessionChanged?.Invoke();
    }

    private async UniTask<AuthResult> AuthenticateAsync(Account account, bool isRegister, CancellationToken cancellationToken)
    {
        LogOut();
        int version = _authenticationVersion;
        AuthResult result;
        if (isRegister)
        {
            result = await _authService.Register(account, cancellationToken);
        }
        else
        {
            result = await _authService.LogIn(account, cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (version != _authenticationVersion)
        {
            throw new OperationCanceledException("다른 인증 요청이 시작되어 이전 응답을 폐기합니다.");
        }

        if (result.IsSuccess)
        {
            if (isRegister)
            {
                // 새 계정에 서버 초기화 전 옛 수입이 들어가지 않도록 같은 이메일의 미전송 기록을 버린다.
                new PendingRequestRepository(account.Email).Clear();
            }

            Email = account.Email;
            AccessToken = result.AccessToken;
            OnSessionChanged?.Invoke();
        }

        return result;
    }
}
