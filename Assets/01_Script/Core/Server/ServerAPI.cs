using Cysharp.Threading.Tasks;
using UnityEngine.Networking;
using System.Threading;

// 게임 API 서버의 상태 코드와 응답 본문을 호출자에게 전달한다.
public static class ServerApi
{
    private const string BaseUrl = "http://127.0.0.1:8000";
    private const int RequestTimeout = 10;

    public static async UniTask<ServerResponse> GetAsync(string path, ServerRequest context = null)
    {
        using (var request = UnityWebRequest.Get(CreateUrl(path)))
        {
            return await SendAsync(request, context);
        }
    }

    public static async UniTask<ServerResponse> PostAsync(string path, string json, ServerRequest context = null)
    {
        using (var request = UnityWebRequest.Post(CreateUrl(path), json, "application/json"))
        {
            return await SendAsync(request, context);
        }
    }

    private static string CreateUrl(string path)
    {
        return path.StartsWith("http://") || path.StartsWith("https://") ? path : BaseUrl + path;
    }

    private static async UniTask<ServerResponse> SendAsync(UnityWebRequest request, ServerRequest context)
    {
        CancellationToken cancellationToken = context?.CancellationToken ?? default;
        cancellationToken.ThrowIfCancellationRequested();
        if (!string.IsNullOrEmpty(context?.AccessToken))
        {
            request.SetRequestHeader("Authorization", "Bearer " + context.AccessToken);
        }

        request.timeout = RequestTimeout;
        if (!string.IsNullOrEmpty(context?.RequestId))
        {
            request.SetRequestHeader("X-Request-Id", context.RequestId);
        }

        if (context?.ExpectedRevision != null)
        {
            request.SetRequestHeader("If-Match", context.ExpectedRevision.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        try
        {
            await request.SendWebRequest().ToUniTask(cancellationToken: cancellationToken);
        }
        catch (UnityWebRequestException)
        {
            // 이미 가입된 계정 같은 HTTP 실패는 호출자가 상태 코드로 판단한다.
            // 연결 실패도 상태 코드 0인 실패 응답으로 전달하며 성공으로 바꾸지 않는다.
        }

        cancellationToken.ThrowIfCancellationRequested();
        return new ServerResponse(request.responseCode, request.downloadHandler.text, request.GetResponseHeader("Retry-After"));
    }
}
