using System;
using System.Threading;
using Cysharp.Threading.Tasks;

// 서버 버전이 같은 출석 표와 진행 중인 표 요청을 재사용한다.
public class ServerAttendanceRewardRepository : IAttendanceRewardRepository
{
    private static string s_cachedUrl;
    private static string s_cachedVersion;
    private static Currency[] s_cachedRewards;
    private static UniTaskCompletionSource<Currency[]> s_pending;

    private readonly string _url;
    private readonly string _version;

    public ServerAttendanceRewardRepository(string url, string version = null)
    {
        _url = url;
        _version = version ?? PlayerDataManager.Instance.AttendanceTableVersion;
    }

    public async UnityEngine.Awaitable<Currency[]> LoadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (s_cachedRewards != null && s_cachedUrl == _url && s_cachedVersion == _version)
        {
            return s_cachedRewards;
        }

        if (s_pending != null)
        {
            await s_pending.Task.AttachExternalCancellation(cancellationToken);
            return await LoadAsync(cancellationToken);
        }

        var completion = new UniTaskCompletionSource<Currency[]>();
        s_pending = completion;
        try
        {
            string url = _url + "?version=" + Uri.EscapeDataString(_version);
            ServerResponse response = await ServerApi.GetAsync(url, new ServerRequest(null, cancellationToken));
            if (!response.IsSuccess)
            {
                throw new ServerRequestException(response);
            }

            Currency[] rewards = AttendanceJsonParser.Parse(response.Body);
            cancellationToken.ThrowIfCancellationRequested();
            s_cachedRewards = rewards;
            s_cachedVersion = _version;
            s_cachedUrl = _url;
            s_pending = null;
            completion.TrySetResult(rewards);
            return rewards;
        }
        catch (Exception exception)
        {
            s_pending = null;
            completion.TrySetException(exception);
            return await completion.Task;
        }
    }
}
