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
    private EconomySync _sync;
    private CancellationTokenSource _sessionCancellation;
    private CancellationTokenSource _loadCancellation;
    private UniTaskCompletionSource _loadCompletion;
    private DateTimeOffset _serverTime;
    private NetworkReachability _lastReachability;
    private float _connectionTimer;

    public event Action<int> OnLoadRetry;
    public event Action OnAvailabilityChanged;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;
    public IQuestRepository QuestRepository => _repository;
    public IAttendanceRepository AttendanceRepository => _repository;
    public IRouletteRepository RouletteRepository => _repository;
    public EconomySync Sync => _sync;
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

        _sync?.Tick(Time.unscaledDeltaTime);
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
            _sync?.Flush();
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
            _sync?.Flush();
        }
    }

    private void OnDestroy()
    {
        if (_repository != null)
        {
            _repository.CanSave = false;
        }

        if (_accountManager != null)
        {
            _accountManager.OnSessionChanged -= OnSessionChanged;
        }

        CancelLoad();
        _sessionCancellation?.Cancel();
        _sessionCancellation?.Dispose();
        if (_repository != null)
        {
            _repository.OnSaveFailure -= OnRefreshFailed;
        }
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

    public UniTask SaveAsync() => _repository.SaveAsync();

    private void OnSessionChanged()
    {
        CancelLoad();
        _sessionCancellation?.Cancel();
        _sessionCancellation?.Dispose();
        if (_repository != null)
        {
            _repository.CanSave = false;
            _repository.OnSaveFailure -= OnRefreshFailed;
        }

        _sessionCancellation = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        var context = new ServerRequest(_accountManager.AccessToken, _sessionCancellation.Token);
        _repository = new PlayerDataRepository(context, _accountManager.Email);
        _repository.OnSaveFailure += OnRefreshFailed;
        _sync = _accountManager.IsSignedIn ? new EconomySync(context, _accountManager.Email, _repository) : null;
        IsLoaded = false;
        IsAvailable = false;
        AttendanceTableVersion = null;
        _serverClock.Reset();
        OnAvailabilityChanged?.Invoke();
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
        LoadCoreAsync(completion, cancellation, isRefresh).Forget();
        return completion.Task;
    }

    private async UniTask LoadCoreAsync(UniTaskCompletionSource completion, CancellationTokenSource cancellation, bool isRefresh)
    {
        PlayerDataRepository repository = _repository;
        try
        {
            if (isRefresh && repository.HasPendingSave)
            {
                await repository.SaveAsync().AttachExternalCancellation(cancellation.Token);
            }

            repository.CanSave = false;
            PlayerLoadResponse response = await ReadWithRetryAsync(cancellation.Token);
            cancellation.Token.ThrowIfCancellationRequested();
            if (isRefresh && response.Revision != repository.Revision)
            {
                throw new ServerRequestException(new ServerResponse(409, "서버 저장 버전이 달라 다시 로그인해야 합니다."));
            }

            if (!isRefresh)
            {
                repository.Apply(response);
            }

            _serverTime = response.ServerTime;
            _serverClock.Restart();
            AttendanceTableVersion = response.AttendanceTableVersion;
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
                repository.CanSave = IsAvailable;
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
        _repository.CanSave = false;
        OnAvailabilityChanged?.Invoke();
    }
}
