using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버의 가입과 로그인 API로 계정을 인증한다.
public class ServerAuthService : IAuthService
{
    private const string LogInPath = "/auth/login";
    private const string RegisterPath = "/auth/register";

    // 서버가 이미 가입한 이메일에 돌려주는 상태코드다.
    private const long EmailAlreadyExistsStatusCode = 400;

    // 서버가 로그인 실패에 돌려주는 상태코드다. 계정 없음과 비밀번호 불일치를 구별해 주지 않는다.
    private const long LogInFailedStatusCode = 401;

    public async UniTask<AuthResult> LogIn(Account account)
    {
        ServerResponse response = await PostAccountAsync(LogInPath, account);
        if (response.IsSuccess)
        {
            return new AuthResult(true, null);
        }

        // 가입을 먼저 해 본 뒤에 로그인하는 흐름이라, 로그인 실패는 비밀번호 불일치로 본다.
        AuthFailReason failReason = response.StatusCode == LogInFailedStatusCode
            ? AuthFailReason.WrongPassword
            : AuthFailReason.ServerError;
        return new AuthResult(false, failReason);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        ServerResponse response = await PostAccountAsync(RegisterPath, account);
        if (response.IsSuccess)
        {
            return new AuthResult(true, null);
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

    private static UniTask<ServerResponse> PostAccountAsync(string path, Account account)
    {
        var requestData = new AccountRequest(account.Email, account.Password);
        return ServerApi.PostAsync(path, JsonUtility.ToJson(requestData));
    }
}
