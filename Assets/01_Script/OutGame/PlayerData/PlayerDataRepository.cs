using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 플레이어 데이터를 서버에서 읽고 변경된 최신 상태를 순서대로 저장한다.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private const string PlayerPath = "/player";

    private PlayerData _playerData = new();
    private UniTaskCompletionSource _saveCompletion;
    private bool _hasPendingSave;

    public void Save(Currency balance)
    {
        _playerData.Set(balance);
        RequestSave();
    }

    public Currency Load(CurrencyType type)
    {
        return _playerData.Get(type);
    }

    public void Save(Upgrade upgrade)
    {
        _playerData.Set(upgrade);
        RequestSave();
    }

    public int Load(UpgradeType type)
    {
        return _playerData.Get(type);
    }

    public async UniTask LoadAsync()
    {
        // 저장 중 다시 읽어 최신 메모리 값을 과거 서버 값으로 덮지 않는다.
        if (_hasPendingSave)
        {
            await SaveAsync();
        }
        else if (_saveCompletion != null)
        {
            await _saveCompletion.Task;
        }

        ServerResponse response = await ServerApi.GetAsync(PlayerPath);
        EnsureSuccess(response);
        PlayerData playerData = JsonUtility.FromJson<PlayerData>(response.Body);
        if (playerData == null)
        {
            throw new InvalidOperationException("서버 플레이어 데이터가 비어 있습니다.");
        }

        playerData.Validate();
        _playerData = playerData;
    }

    public UniTask SaveAsync()
    {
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
        if (_saveCompletion == null)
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
                ServerResponse response = await ServerApi.PostAsync(PlayerPath, json);
                EnsureSuccess(response);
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
            throw new InvalidOperationException("서버 플레이어 데이터 요청에 실패했습니다. HTTP " + response.StatusCode);
        }
    }

    private static void OnSaveFailed(Exception exception)
    {
        Debug.LogError("플레이어 데이터 저장에 실패했습니다. 서버 연결을 확인한 뒤 다시 저장하세요. " + exception.Message);
    }
}
