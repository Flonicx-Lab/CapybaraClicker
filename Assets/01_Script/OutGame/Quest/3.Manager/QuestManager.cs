using System;
using System.Collections.Generic;
using UnityEngine;

// 서버 표와 확정 기록으로 줄별 진행 상태를 보여 주고 변경과 날짜 경과를 알린다.
public class QuestManager : SingletonBehaviour<QuestManager>
{
    private readonly Dictionary<QuestType, Quest> _questsByType = new();
    private RequestQueue _queue;
    private QuestDailyReset _dailyReset;

    public event Action OnQuestChanged;
    public event Action OnDayOver;

    public bool IsDayOver => _dailyReset != null && PlayerDataManager.Instance.IsAvailable &&
        !_queue.IsCommandPending && _dailyReset.IsNewDay(PlayerDataManager.Instance.Today);

    public bool HasClaimable
    {
        get
        {
            foreach (QuestType type in _questsByType.Keys)
            {
                if (CanClaim(type))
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

        // 로그인 가드는 다른 매니저가 LoginScene으로 돌려보내므로 여기서는 저장소만 만들지 않는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsSignedIn)
        {
            return;
        }

        _queue = PlayerDataManager.Instance.Queue;
        LoadQuests();
        PlayerDataManager.Instance.OnAvailabilityChanged += OnAvailabilityChanged;
        PlayerDataManager.Instance.OnPlayerDataChanged += OnPlayerDataChanged;
        _queue.OnQueueChanged += OnAvailabilityChanged;
    }

    private void Update()
    {
        // 초기화 요청은 UseCase가 보내므로 매니저는 알리기만 한다.
        if (IsDayOver)
        {
            OnDayOver?.Invoke();
        }
    }

    private void OnDestroy()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnAvailabilityChanged -= OnAvailabilityChanged;
            PlayerDataManager.Instance.OnPlayerDataChanged -= OnPlayerDataChanged;
        }

        if (_queue != null)
        {
            _queue.OnQueueChanged -= OnAvailabilityChanged;
        }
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
        OnQuestChanged?.Invoke();
    }

    // 화면의 진행도가 앞서 있어도 수령은 서버가 확인한 진행도로만 켠다.
    public bool CanClaim(QuestType type)
    {
        if (!PlayerDataManager.Instance.IsAvailable || _queue.IsCommandPending)
        {
            return false;
        }

        Quest quest = GetEntity(type);
        return !quest.IsCompleted &&
            PlayerDataManager.Instance.Data.GetQuestProgress(type) >= quest.CurrentStep.Target;
    }

    private void LoadQuests()
    {
        PlayerData data = PlayerDataManager.Instance.Data;
        _questsByType.Clear();
        foreach (QuestSpec spec in PlayerDataManager.Instance.Tables.Quest.Quests)
        {
            double progress = data.GetQuestProgress(spec.Type) + GetPendingProgress(spec.Type);
            _questsByType.Add(spec.Type, new Quest(spec, progress, data.GetClaimedStepCount(spec.Type)));
        }

        _dailyReset = new QuestDailyReset(data.QuestResetDate);
    }

    private double GetPendingProgress(QuestType type)
    {
        return type switch
        {
            QuestType.Click => _queue.PendingClicks,
            QuestType.GoldEarned => _queue.PendingGold,
            _ => 0d,
        };
    }

    private void OnPlayerDataChanged()
    {
        LoadQuests();
        OnQuestChanged?.Invoke();
    }

    private Quest GetEntity(QuestType type)
    {
        if (!_questsByType.TryGetValue(type, out Quest quest))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "퀘스트 표에 없는 줄입니다.");
        }

        return quest;
    }

    private void OnAvailabilityChanged()
    {
        OnQuestChanged?.Invoke();
    }
}
