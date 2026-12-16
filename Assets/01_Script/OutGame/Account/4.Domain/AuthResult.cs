// 인증 성공 여부와 실패 원인 및 서버 인증 토큰을 보관한다.
public class AuthResult
{
    public bool IsSuccess { get; }
    public AuthFailReason? FailReason { get; }
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        AccessToken = accessToken;
    }
}
