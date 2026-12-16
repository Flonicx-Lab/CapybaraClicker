using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 클릭 수입을 5초마다 묶고 구매와 지급 요청까지 순서대로 서버에 보내며, 응답의 확정 값을 알린다.
public class EconomySync
{
    private const float BatchInterval = 5f;
    private const int MaxRetryCount = 2;
    private const int FirstRetryDelay = 1;
    private const int SecondRetryDelay = 3;

    private readonly ServerRequest _context;
    private readonly string _email;
    private readonly PlayerDataRepository _repository;
    private readonly PendingRequestRepository _store;
    private readonly List<SyncRequest> _queue;
    private readonly Dictionary<string, UniTaskCompletionSource<bool>> _purchaseWaitersById = new();
    private double _unsealedGold;
    private float _timer;
    private bool _isSending;
    private bool _isStopped;

    public event Action<PlayerData> OnConfirmed;
    public event Action OnPendingChanged;

    public bool IsPurchasePending
    {
        get
        {
            foreach (SyncRequest request in _queue)
            {
                if (request.IsPurchase)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public EconomySync(ServerRequest context, string email, PlayerDataRepository repository)
    {
        _context = context;
        _email = email;
        _repository = repository;
        _store = new PendingRequestRepository(email);
        _queue = _store.Load();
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

    public void RecordIncome(double amount)
    {
        _unsealedGold += amount;
    }

    public void RecordCredit(CurrencyType type, double amount)
    {
        Enqueue(SyncRequest.CreateCredit(type, amount));
    }

    public UniTask<bool> PurchaseAsync(UpgradeType type)
    {
        // 구매 판정이 대기 수입을 반영한 잔액으로 이뤄지도록 수입 요청을 먼저 보낸다.
        SealIncome();
        var request = SyncRequest.CreatePurchase(type);
        var waiter = new UniTaskCompletionSource<bool>();
        _purchaseWaitersById[request.Id] = waiter;
        Enqueue(request);
        return waiter.Task;
    }

    public double GetPending(CurrencyType type)
    {
        double pending = type == CurrencyType.Gold ? _unsealedGold : 0d;
        foreach (SyncRequest request in _queue)
        {
            pending += request.GetPendingAmount(type);
        }

        return pending;
    }

    private void SealIncome()
    {
        if (_unsealedGold <= 0d)
        {
            return;
        }

        double amount = _unsealedGold;
        _unsealedGold = 0d;
        Enqueue(SyncRequest.CreateIncome(amount));
    }

    private void Enqueue(SyncRequest request)
    {
        _queue.Add(request);
        _store.Save(_queue);
        OnPendingChanged?.Invoke();
        StartSending();
    }

    private void StartSending()
    {
        if (_isSending || _isStopped || _queue.Count == 0)
        {
            return;
        }

        SendQueueAsync().Forget();
    }

    private async UniTask SendQueueAsync()
    {
        _isSending = true;
        try
        {
            while (_queue.Count > 0 && !_isStopped)
            {
                if (!await TrySendAsync(_queue[0]))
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
                ServerRequest context = _context.WithRequestId(request.Id);
                ServerResponse response = await ServerApi.PostAsync(request.Path, request.Body, context);
                if (!response.IsSuccess)
                {
                    throw new ServerRequestException(response);
                }

                Complete(request, response);
                return true;
            }
            catch (ServerRequestException exception)
            {
                if (exception.IsAuthenticationFailure)
                {
                    _isStopped = true;
                    Debug.LogWarning("로그인이 만료되어 수입 전송을 멈춥니다. 미전송 기록은 보관합니다. " + exception.Message);
                    return false;
                }

                if (!exception.CanRetry)
                {
                    Reject(request, exception);
                    return true;
                }

                if (attempt >= MaxRetryCount)
                {
                    return false;
                }

                await UniTask.Delay(GetRetryDelay(attempt, exception), ignoreTimeScale: true,
                    cancellationToken: _context.CancellationToken);
            }
        }
    }

    private void Complete(SyncRequest request, ServerResponse response)
    {
        PlayerLoadResponse confirmed = JsonUtility.FromJson<PlayerLoadResponse>(response.Body);
        confirmed.Validate(_email);
        RemoveFromQueue(request);
        _repository.ApplyEconomy(confirmed.PlayerData);
        OnConfirmed?.Invoke(confirmed.PlayerData);
        ResolvePurchase(request, true);
    }

    private void Reject(SyncRequest request, ServerRequestException exception)
    {
        Debug.LogWarning("서버가 요청을 거절해 폐기합니다. " + exception.Message);
        RemoveFromQueue(request);
        OnPendingChanged?.Invoke();
        ResolvePurchase(request, false);
    }

    private void RemoveFromQueue(SyncRequest request)
    {
        _queue.Remove(request);
        _store.Save(_queue);
    }

    private void ResolvePurchase(SyncRequest request, bool isPurchased)
    {
        if (_purchaseWaitersById.Remove(request.Id, out UniTaskCompletionSource<bool> waiter))
        {
            waiter.TrySetResult(isPurchased);
        }
    }

    private static TimeSpan GetRetryDelay(int attempt, ServerRequestException exception)
    {
        var delay = TimeSpan.FromSeconds(attempt == 0 ? FirstRetryDelay : SecondRetryDelay);
        return exception.RetryDelay > delay ? exception.RetryDelay : delay;
    }
}
