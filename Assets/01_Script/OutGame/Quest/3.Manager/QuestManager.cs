using System;
using System.Collections.Generic;
using UnityEngine;

// 퀘스트 표를 검사하고 줄별 진행 상태를 보관·저장하며 변경을 알린다.
public class QuestManager : SingletonBehaviour<QuestManager>
{
    private const float ProgressSaveDelay = 5f; // 클릭마다 저장하지 않고 모아서 저장하는 최대 지연

    [SerializeField] private QuestTableSO _questTable;

    private readonly Dictionary<QuestType, Quest> _questsByType = new();
    private IQuestRepository _repository;
    private bool _hasUnsavedProgress;
    private float _unsavedTimer;

    public event Action OnQuestChanged;

    public bool HasClaimable
    {
        get
        {
            foreach (Quest quest in _questsByType.Values)
            {
                if (quest.CanClaim)
                {
                    return true;
                }
            }

            return false;
        }
    }

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        if (_questTable == null)
        {
            throw new InvalidOperationException("퀘스트 표가 연결되지 않았습니다. 인스펙터에서 QuestTableSO를 연결하세요.");
        }

        _questTable.Validate();

        // 로그인 가드는 다른 매니저가 LoginScene으로 돌려보내므로 여기서는 저장소만 만들지 않는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            return;
        }

        _repository = new PlayerPrefsQuestRepository(AccountManager.Instance.Email);
        foreach (QuestSpec spec in _questTable.Quests)
        {
            _questsByType.Add(spec.Type, _repository.Load(spec));
        }
    }

    private void Update()
    {
        if (!_hasUnsavedProgress)
        {
            return;
        }

        _unsavedTimer += Time.unscaledDeltaTime;
        if (_unsavedTimer >= ProgressSaveDelay)
        {
            SaveUnsavedProgress();
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            SaveUnsavedProgress();
        }
    }

    private void OnDestroy()
    {
        SaveUnsavedProgress();
    }

    public IReadOnlyQuest Get(QuestType type)
    {
        return GetEntity(type);
    }

    public void Record(QuestType type, double amount)
    {
        if (amount <= 0d)
        {
            return;
        }

        GetEntity(type).AddProgress(amount);
        if (!_hasUnsavedProgress)
        {
            _hasUnsavedProgress = true;
            _unsavedTimer = 0f;
        }

        OnQuestChanged?.Invoke();
    }

    public bool TryClaim(QuestType type, out Currency reward)
    {
        Quest quest = GetEntity(type);
        if (!quest.TryClaim(out reward))
        {
            return false;
        }

        _repository.Save(quest);
        OnQuestChanged?.Invoke();
        return true;
    }

    public List<Currency> ClaimAll()
    {
        var rewards = new List<Currency>();
        foreach (Quest quest in _questsByType.Values)
        {
            List<Currency> questRewards = quest.ClaimAll();
            if (questRewards.Count == 0)
            {
                continue;
            }

            _repository.Save(quest);
            rewards.AddRange(questRewards);
        }

        if (rewards.Count > 0)
        {
            OnQuestChanged?.Invoke();
        }

        return rewards;
    }

    private Quest GetEntity(QuestType type)
    {
        if (!_questsByType.TryGetValue(type, out Quest quest))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "퀘스트 표에 없는 줄입니다.");
        }

        return quest;
    }

    private void SaveUnsavedProgress()
    {
        if (!_hasUnsavedProgress)
        {
            return;
        }

        foreach (Quest quest in _questsByType.Values)
        {
            _repository.Save(quest);
        }

        _hasUnsavedProgress = false;
    }
}
