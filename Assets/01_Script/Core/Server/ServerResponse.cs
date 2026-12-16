// 게임 API 서버가 돌려주는 상태 코드와 본문(데이터)를 담는 클래스
public class ServerResponse
{
    public ServerResponse(long statusCode, string body, string retryAfter = null)
    {
        StatusCode = statusCode;
        Body = body;
        RetryAfter = retryAfter;
    }

    public long StatusCode { get; }
    public string Body { get; }
    public string RetryAfter { get; }
    public System.TimeSpan RetryDelay => GetRetryDelay();

    public bool IsSuccess => 200 <= StatusCode && StatusCode < 300;

    private System.TimeSpan GetRetryDelay()
    {
        if (int.TryParse(RetryAfter, out int seconds) && seconds > 0)
        {
            return System.TimeSpan.FromSeconds(seconds);
        }

        if (System.DateTimeOffset.TryParse(RetryAfter, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal, out System.DateTimeOffset retryAt))
        {
            System.TimeSpan delay = retryAt - System.DateTimeOffset.UtcNow;
            return delay > System.TimeSpan.Zero ? delay : System.TimeSpan.Zero;
        }

        return System.TimeSpan.Zero;
    }
}
