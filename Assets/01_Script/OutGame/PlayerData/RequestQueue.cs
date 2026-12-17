using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버 요청을 쌓인 순서대로 하나씩 보내고 서버가 확정한 응답을 알린다.
public class RequestQueue
{
    private const float BatchInterval = 5f;
    private const int MaxRetryCount = 2;
    private const int FirstRetryDelay = 1;
    private const int SecondRetryDelay = 3;

    private readonly ServerRequest _context;
    private readonly string _email;
    private readonly IPendingRequestRepository _repository;
    private readonly IncomeBatch _income = new();
    private readonly List<SyncRequest> _requests;
    private readonly Dictionary<string, UniTaskCompletionSource<PlayerLoadResponse>> _waitersById = new();
    private float _timer;
    private bool _isSending;
    private bool _isStopped;

    public RequestQueue(ServerRequest context, string email, IPendingRequestRepository repository)
    {
        _context = context;
        _email = email;
        _repository = repository;
        _requests = repository.Load();
    }

    public event Action<PlayerLoadResponse> OnConfirmed;
    public event Action OnQueueChanged;

    public bool IsCommandPending
    {
        get
        {
            foreach (SyncRequest request in _requests)
            {
                if (request.IsCommand)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public double PendingGold
    {
        get
        {
            double gold = _income.Gold;
            foreach (SyncRequest request in _requests)
            {
                gold += request.Gold;
            }

            return gold;
        }
    }

    public double PendingClicks
    {
        get
        {
            double clicks = _income.Clicks;
            foreach (SyncRequest request in _requests)
            {
                clicks += request.Clicks;
            }

            return clicks;
        }
    }

    public void RecordIncome(double gold, bool isManualClick)
    {
        _income.Record(gold, isManualClick);
    }

    public void Tick(float deltaTime)
    {
        _timer += deltaTime;
        if (_timer < BatchInterval)
        {
            return;
        }

        _timer = 0f;
        Flush();
    }

    // 앱이 멈추거나 끝날 때와 5초 주기마다 쌓인 수입을 요청으로 확정하고 전송을 시작한다.
    public void Flush()
    {
        SealIncome();
        StartSending();
    }

    // 서버가 거절하면 null을 돌려준다.
    public UniTask<PlayerLoadResponse> SendCommandAsync(string path, string body)
    {
        // 서버가 대기 수입을 반영한 상태로 판정하도록 수입 요청을 먼저 보낸다.
        SealIncome();
        var request = SyncRequest.CreateCommand(path, body);
        var waiter = new UniTaskCompletionSource<PlayerLoadResponse>();
        _waitersById[request.Id] = waiter;
        Enqueue(request);
        return waiter.Task;
    }

    private void SealIncome()
    {
        if (_income.TrySeal(out SyncRequest request))
        {
            Enqueue(request);
        }
    }

    private void Enqueue(SyncRequest request)
    {
        _requests.Add(request);
        _repository.Save(_requests);
        OnQueueChanged?.Invoke();
        StartSending();
    }

    private void StartSending()
    {
        if (_isSending || _isStopped || _requests.Count == 0)
        {
            return;
        }

        SendAllAsync().Forget();
    }

    private async UniTask SendAllAsync()
    {
        _isSending = true;
        try
        {
            while (_requests.Count > 0 && !_isStopped)
            {
                if (!await TrySendAsync(_requests[0]))
                {
                    return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // 로그아웃이나 계정 변경으로 이 세션의 전송이 끝났다. 남은 요청은 디스크에 있다.
        }
        finally
        {
            _isSending = false;
        }
    }

    // 요청이 끝나면 true, 다음 주기에 같은 요청 ID로 다시 보내야 하면 false를 돌려준다.
    private async UniTask<bool> TrySendAsync(SyncRequest request)
    {
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                Complete(request, await PostAsync(request));
                return true;
            }
            catch (ServerRequestException exception)
            {
                if (!exception.CanRetry || attempt >= MaxRetryCount)
                {
                    return HandleFailure(request, exception);
                }

                await UniTask.Delay(GetRetryDelay(attempt, exception), ignoreTimeScale: true,
                    cancellationToken: _context.CancellationToken);
            }
        }
    }

    private async UniTask<PlayerLoadResponse> PostAsync(SyncRequest request)
    {
        ServerRequest context = _context.WithRequestId(request.Id);
        ServerResponse response = await ServerApi.PostAsync(request.Path, request.Body, context);
        if (!response.IsSuccess)
        {
            throw new ServerRequestException(response);
        }

        PlayerLoadResponse confirmed = JsonUtility.FromJson<PlayerLoadResponse>(response.Body);
        confirmed.Validate(_email);
        return confirmed;
    }

    private void Complete(SyncRequest request, PlayerLoadResponse confirmed)
    {
        Remove(request);
        OnConfirmed?.Invoke(confirmed);
        OnQueueChanged?.Invoke();
        Resolve(request, confirmed);
    }

    private bool HandleFailure(SyncRequest request, ServerRequestException exception)
    {
        if (exception.IsAuthenticationFailure)
        {
            _isStopped = true;
            Debug.LogWarning("로그인이 만료되어 전송을 멈춥니다. 미전송 기록은 보관합니다. " + exception.Message);
            return false;
        }

        if (exception.CanRetry)
        {
            return false;
        }

        Debug.LogWarning("서버가 요청을 거절해 폐기합니다. " + exception.Message);
        Remove(request);
        OnQueueChanged?.Invoke();
        Resolve(request, null);
        return true;
    }

    private void Remove(SyncRequest request)
    {
        _requests.Remove(request);
        _repository.Save(_requests);
    }

    private void Resolve(SyncRequest request, PlayerLoadResponse confirmed)
    {
        if (_waitersById.Remove(request.Id, out UniTaskCompletionSource<PlayerLoadResponse> waiter))
        {
            waiter.TrySetResult(confirmed);
        }
    }

    private static TimeSpan GetRetryDelay(int attempt, ServerRequestException exception)
    {
        var delay = TimeSpan.FromSeconds(attempt == 0 ? FirstRetryDelay : SecondRetryDelay);
        return exception.RetryDelay > delay ? exception.RetryDelay : delay;
    }
}
