using System.Threading;

// 한 요청이 사용할 인증 정보와 취소 수명을 묶는다.
public class ServerRequest
{
    public string AccessToken { get; }
    public CancellationToken CancellationToken { get; }
    public long? ExpectedRevision { get; }

    public ServerRequest(string accessToken, CancellationToken cancellationToken, long? expectedRevision = null)
    {
        AccessToken = accessToken;
        CancellationToken = cancellationToken;
        ExpectedRevision = expectedRevision;
    }
}
