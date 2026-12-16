using System.Threading;

// 한 요청이 사용할 인증 정보와 취소 수명을 묶는다.
public class ServerRequest
{
    public string AccessToken { get; }
    public CancellationToken CancellationToken { get; }
    public long? ExpectedRevision { get; }
    public string RequestId { get; private set; }

    public ServerRequest(string accessToken, CancellationToken cancellationToken, long? expectedRevision = null)
    {
        AccessToken = accessToken;
        CancellationToken = cancellationToken;
        ExpectedRevision = expectedRevision;
    }

    // 같은 요청 ID로 다시 보내면 서버가 처음 응답을 돌려주므로, 재전송은 같은 ID를 써야 한다.
    public ServerRequest WithRequestId(string requestId)
    {
        var request = new ServerRequest(AccessToken, CancellationToken, ExpectedRevision);
        request.RequestId = requestId;
        return request;
    }
}
