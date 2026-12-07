public class AuthResult
{
    public AuthResult(bool isSuccess, AuthFailReason? failReason)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
    }

    public bool IsSuccess { get; }
    public AuthFailReason? FailReason { get; }
}