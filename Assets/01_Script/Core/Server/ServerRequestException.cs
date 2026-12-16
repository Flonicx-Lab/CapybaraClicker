using System;

// HTTP 실패를 인증 오류와 재시도 가능한 일시 오류로 구분한다.
public class ServerRequestException : Exception
{
    public long StatusCode { get; }
    public bool IsAuthenticationFailure => StatusCode == 401 || StatusCode == 403;
    public bool CanRetry => StatusCode == 0 || StatusCode == 408 || StatusCode == 429 ||
        StatusCode == 500 || StatusCode == 502 || StatusCode == 503 || StatusCode == 504;
    public TimeSpan RetryDelay { get; }

    public ServerRequestException(ServerResponse response)
        : base("서버 요청에 실패했습니다. HTTP " + response.StatusCode)
    {
        StatusCode = response.StatusCode;
        RetryDelay = response.RetryDelay;
    }
}
