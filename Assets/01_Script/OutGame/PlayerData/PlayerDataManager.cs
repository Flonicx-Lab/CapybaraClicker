using System;
using System.Diagnostics;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 계정별 로드를 공유하고 서버 시각과 연결 상태를 씬 전환 후에도 유지한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private const int MaxRetryCount = 2;
    private const int FirstRetryDelay = 1;
    private const int SecondRetryDelay = 3;
    private const float ConnectionCheckInterval = 1f;

    private readonly Stopwatch _serverClock = new();
    private AccountManager _accountManager;
    private PlayerDataRepository _repository;
    private readonly IGameTableRepository _tableRepository = new ServerGameTableRepository();
    private RequestQueue _queue;
    private CancellationTokenSource _sessionCancellation;
    private CancellationTokenSource _loadCancellation;
    private UniTaskCompletionSource _loadCompletion;
    private DateTimeOffset _serverTime;
    private NetworkReachability _lastReachability;
    private float _connectionTimer;

    public event Action<int> OnLoadRetry;
    public event Action OnAvailabilityChanged;
    public event Action OnPlayerDataChanged;

    public PlayerData Data => _repository.Data;
    public RequestQueue Queue => _queue;
    public GameTables Tables { get; private set; }
    public bool IsLoaded { get; private set; }
    public bool IsAvailable { get; private set; }
    public DateTime Today => _serverTime.Add(_serverClock.Elapsed).Date;
    public DateTime Now => _serverTime.Add(_serverClock.Elapsed).DateTime;
    public string AttendanceTableVersion { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (Instance != this)
        {
            return;
        }

        _accountManager = AccountManager.Instance;
        _accountManager.OnSessionChanged += OnSessionChanged;
        OnSessionChanged();
        _lastReachability = Application.internetReachability;
    }

    private void Update()
    {
        if (!IsLoaded)
        {
            return;
        }

        _queue?.Tick(Time.unscaledDeltaTime);
        _connectionTimer += Time.unscaledDeltaTime;
        if (_connectionTimer < ConnectionCheckInterval)
        {
            return;
        }

        _connectionTimer = 0f;
        NetworkReachability reachability = Application.internetReachability;
        if (reachability == _lastReachability)
        {
            return;
        }

        _lastReachability = reachability;
        if (reachability != NetworkReachability.NotReachable)
        {
            RefreshAsync().Forget(OnRefreshFailed);
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && IsLoaded)
        {
            RefreshAsync().Forget(OnRefreshFailed);
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused && IsLoaded)
        {
            _queue?.Flush();
        }

        if (!isPaused && IsLoaded)
        {
            RefreshAsync().Forget(OnRefreshFailed);
        }
    }

    private void OnApplicationQuit()
    {
        if (IsLoaded)
        {
            _queue?.Flush();
        }
    }

    private void OnDestroy()
    {
        if (_accountManager != null)
        {
            _accountManager.OnSessionChanged -= OnSessionChanged;
        }

        CancelLoad();
        _sessionCancellation?.Cancel();
        _sessionCancellation?.Dispose();
    }

    public UniTask LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoaded && IsAvailable)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return UniTask.CompletedTask;
        }

        return StartLoad(IsLoaded, cancellationToken);
    }

    public UniTask RefreshAsync(CancellationToken cancellationToken = default)
    {
        return StartLoad(IsLoaded, cancellationToken);
    }

    public void CancelLoad()
    {
        _loadCancellation?.Cancel();
        _loadCancellation = null;
        _loadCompletion = null;
    }

    private void OnSessionChanged()
    {
        CancelLoad();
        _sessionCancellation?.Cancel();
        _sessionCancellation?.Dispose();
        _sessionCancellation = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        var context = new ServerRequest(_accountManager.AccessToken, _sessionCancellation.Token);
        _repository = new PlayerDataRepository(context, _accountManager.Email);
        _queue = CreateQueue(context);
        IsLoaded = false;
        IsAvailable = false;
        AttendanceTableVersion = null;
        _serverClock.Reset();
        OnAvailabilityChanged?.Invoke();
    }

    private RequestQueue CreateQueue(ServerRequest context)
    {
        if (!_accountManager.IsSignedIn)
        {
            return null;
        }

        var queue = new RequestQueue(context, _accountManager.Email,
            new PendingRequestRepository(_accountManager.Email));
        queue.OnConfirmed += OnQueueConfirmed;
        return queue;
    }

    private void OnQueueConfirmed(PlayerLoadResponse confirmed)
    {
        Apply(confirmed);
    }

    private void Apply(PlayerLoadResponse response)
    {
        if (!_repository.TryApply(response))
        {
            return;
        }

        _serverTime = response.ServerTime;
        _serverClock.Restart();
        AttendanceTableVersion = response.AttendanceTableVersion;
        OnPlayerDataChanged?.Invoke();
    }

    private UniTask StartLoad(bool isRefresh, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_accountManager.IsSignedIn)
        {
            throw new ServerRequestException(new ServerResponse(401, string.Empty));
        }

        if (_loadCompletion != null)
        {
            return _loadCompletion.Task.AttachExternalCancellation(cancellationToken);
        }

        var completion = new UniTaskCompletionSource();
        var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_sessionCancellation.Token, cancellationToken);
        _loadCompletion = completion;
        _loadCancellation = cancellation;
        IsAvailable = false;
        OnAvailabilityChanged?.Invoke();
        LoadCoreAsync(completion, cancellation).Forget();
        return completion.Task;
    }

    private async UniTask LoadCoreAsync(UniTaskCompletionSource completion, CancellationTokenSource cancellation)
    {
        PlayerDataRepository repository = _repository;
        try
        {
            PlayerLoadResponse response = await ReadWithRetryAsync(cancellation.Token);
            cancellation.Token.ThrowIfCancellationRequested();
            Apply(response);
            IsLoaded = true;
            IsAvailable = true;
            CompleteLoad(completion);
            completion.TrySetResult();
        }
        catch (OperationCanceledException)
        {
            CompleteLoad(completion);
            completion.TrySetCanceled();
        }
        catch (Exception exception)
        {
            CompleteLoad(completion);
            completion.TrySetException(exception);
        }
        finally
        {
            if (repository == _repository)
            {
                OnAvailabilityChanged?.Invoke();
            }

            cancellation.Dispose();
        }
    }

    private async UniTask<PlayerLoadResponse> ReadWithRetryAsync(CancellationToken cancellationToken)
    {
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                PlayerLoadResponse response = await _repository.ReadAsync(cancellationToken);
                var rewards = new ServerAttendanceRewardRepository("/tables/attendance_reward", response.AttendanceTableVersion);
                await rewards.LoadAsync(cancellationToken);
                Tables = await _tableRepository.LoadAsync(cancellationToken);
                return response;
            }
            catch (ServerRequestException exception)
            {
                if (!exception.CanRetry || attempt >= MaxRetryCount)
                {
                    throw;
                }

                var delay = TimeSpan.FromSeconds(attempt == 0 ? FirstRetryDelay : SecondRetryDelay);
                if (exception.RetryDelay > delay)
                {
                    delay = exception.RetryDelay;
                }

                OnLoadRetry?.Invoke(attempt + 1);
                await UniTask.Delay(delay, ignoreTimeScale: true, cancellationToken: cancellationToken);
            }
        }
    }

    private void CompleteLoad(UniTaskCompletionSource completion)
    {
        if (_loadCompletion == completion)
        {
            _loadCompletion = null;
            _loadCancellation = null;
        }
    }

    private void OnRefreshFailed(Exception exception)
    {
        if (exception is OperationCanceledException)
        {
            return;
        }

        UnityEngine.Debug.LogWarning("서버 연결 확인에 실패해 구매와 보상 수령을 제한합니다. " + exception.Message, this);
        IsAvailable = false;
        OnAvailabilityChanged?.Invoke();
    }
}
