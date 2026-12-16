using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버의 가입과 로그인 API를 호출해 인증 토큰을 받는다.
public class ServerAuthService : IAuthService
{
    private const string LogInPath = "/auth/login";
    private const string RegisterPath = "/auth/register";
    private const long EmailAlreadyExistsStatusCode = 400;
    private const long LogInFailedStatusCode = 401;

    public async UniTask<AuthResult> LogIn(Account account, CancellationToken cancellationToken = default)
    {
        ServerResponse response = await PostAccountAsync(LogInPath, account, cancellationToken);
        if (response.IsSuccess)
        {
            return CreateSuccess(response);
        }

        AuthFailReason failReason = response.StatusCode == LogInFailedStatusCode
            ? AuthFailReason.WrongPassword
            : AuthFailReason.ServerError;
        return new AuthResult(false, failReason);
    }

    public async UniTask<AuthResult> Register(Account account, CancellationToken cancellationToken = default)
    {
        ServerResponse response = await PostAccountAsync(RegisterPath, account, cancellationToken);
        if (response.IsSuccess)
        {
            return CreateSuccess(response);
        }

        AuthFailReason failReason = response.StatusCode == EmailAlreadyExistsStatusCode
            ? AuthFailReason.EmailAlreadyExists
            : AuthFailReason.ServerError;
        return new AuthResult(false, failReason);
    }

    public void LogOut()
    {
        return;
    }

    private static AuthResult CreateSuccess(ServerResponse response)
    {
        ServerAuthResponse authentication = JsonUtility.FromJson<ServerAuthResponse>(response.Body);
        if (authentication == null || string.IsNullOrEmpty(authentication.AccessToken))
        {
            return new AuthResult(false, AuthFailReason.ServerError);
        }

        return new AuthResult(true, null, authentication.AccessToken);
    }

    private static UniTask<ServerResponse> PostAccountAsync(string path, Account account, CancellationToken cancellationToken)
    {
        var requestData = new AccountRequest(account.Email, account.Password);
        return ServerApi.PostAsync(path, JsonUtility.ToJson(requestData), new ServerRequest(null, cancellationToken));
    }
}
