using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 계정의 플레이어 상태를 한 번에 읽고 변경된 최신 상태를 순서대로 저장한다.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository, IQuestRepository,
    IAttendanceRepository, IRouletteRepository
{
    private const string PlayerPath = "/player";

    private readonly ServerRequest _context;
    private readonly string _email;
    private PlayerData _playerData = new();
    private UniTaskCompletionSource _saveCompletion;
    private bool _hasPendingSave;

    public event Action<Exception> OnSaveFailure;

    public long Revision { get; private set; }
    public PlayerLoadResponse LastLoad { get; private set; }
    public bool CanSave { get; set; } = true;
    public bool HasPendingSave => _hasPendingSave || _saveCompletion != null;

    public PlayerDataRepository(ServerRequest context = null, string email = null)
    {
        _context = context;
        _email = email;
    }

    public void Save(Currency balance)
    {
        _playerData.Set(balance);
        RequestSave();
    }

    public Currency Load(CurrencyType type) => _playerData.Get(type);

    public void Save(Upgrade upgrade)
    {
        _playerData.Set(upgrade);
        RequestSave();
    }

    public int Load(UpgradeType type) => _playerData.Get(type);

    public void Save(IReadOnlyQuest quest)
    {
        _playerData.Set(quest);
        RequestSave();
    }

    public Quest Load(QuestSpec spec) => _playerData.GetQuest(spec);

    public void SaveResetDate(DateTime resetDate)
    {
        _playerData.SetResetDate(resetDate);
        RequestSave();
    }

    public DateTime LoadResetDate() => _playerData.QuestResetDate;

    public void Save(Attendance attendance)
    {
        _playerData.Set(attendance);
        RequestSave();
    }

    Attendance IAttendanceRepository.Load() => _playerData.GetAttendance();

    public void Save(IReadOnlyRoulette roulette)
    {
        _playerData.Set(roulette);
        RequestSave();
    }

    Roulette IRouletteRepository.Load() => _playerData.GetRoulette();

    public async UniTask LoadAsync(CancellationToken cancellationToken = default)
    {
        PlayerLoadResponse response = await ReadAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        Apply(response);
    }

    public void Apply(PlayerLoadResponse response)
    {
        _playerData = response.PlayerData;
        Revision = response.Revision;
        LastLoad = response;
    }

    public void ApplyEconomy(PlayerData confirmed)
    {
        _playerData.CopyEconomyFrom(confirmed);
    }

    public async UniTask<PlayerLoadResponse> ReadAsync(CancellationToken cancellationToken)
    {
        var context = new ServerRequest(_context?.AccessToken, cancellationToken);
        ServerResponse response = await ServerApi.GetAsync(PlayerPath, context);
        EnsureSuccess(response);
        PlayerLoadResponse snapshot = JsonUtility.FromJson<PlayerLoadResponse>(response.Body);
        if (snapshot == null)
        {
            throw new InvalidOperationException("서버 플레이어 데이터가 비어 있습니다.");
        }

        snapshot.Validate(_email);
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot;
    }

    public UniTask SaveAsync()
    {
        _context?.CancellationToken.ThrowIfCancellationRequested();
        _hasPendingSave = true;
        if (_saveCompletion != null)
        {
            return _saveCompletion.Task;
        }

        var completion = new UniTaskCompletionSource();
        _saveCompletion = completion;
        SavePendingAsync(completion).Forget();
        return completion.Task;
    }

    private void RequestSave()
    {
        _hasPendingSave = true;
        if (CanSave && _saveCompletion == null)
        {
            SaveAsync().Forget(OnSaveFailed);
        }
    }

    private async UniTask SavePendingAsync(UniTaskCompletionSource completion)
    {
        try
        {
            while (_hasPendingSave)
            {
                _hasPendingSave = false;
                string json = JsonUtility.ToJson(_playerData);
                var context = new ServerRequest(_context?.AccessToken, _context?.CancellationToken ?? default, Revision);
                ServerResponse response = await ServerApi.PostAsync(PlayerPath, json, context);
                EnsureSuccess(response);
                PlayerLoadResponse saved = JsonUtility.FromJson<PlayerLoadResponse>(response.Body);
                saved.Validate(_email);
                Revision = saved.Revision;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                // 검증 중에는 전송 시도가 아니라 서버가 확인한 저장값을 보여 준다.
                Debug.Log("서버 저장 완료: HTTP " + response.StatusCode + ", 버전 " + Revision +
                    ", " + JsonUtility.ToJson(saved.PlayerData));
#endif
            }
        }
        catch (Exception exception)
        {
            _hasPendingSave = true;
            _saveCompletion = null;
            completion.TrySetException(exception);
            return;
        }

        _saveCompletion = null;
        completion.TrySetResult();
    }

    private static void EnsureSuccess(ServerResponse response)
    {
        if (!response.IsSuccess)
        {
            throw new ServerRequestException(response);
        }
    }

    private void OnSaveFailed(Exception exception)
    {
        if (exception is OperationCanceledException)
        {
            return;
        }

        CanSave = false;
        OnSaveFailure?.Invoke(exception);
        Debug.LogError("플레이어 데이터 저장에 실패했습니다. 서버 연결을 확인한 뒤 다시 저장하세요. " + exception.Message);
    }
}
