using System;
using System.Collections.Generic;
using UnityEngine;

// 서버에 아직 보내지 못한 요청을 계정(이메일)마다 PlayerPrefs에 보관하고 다시 불러온다.
public class PendingRequestRepository : IPendingRequestRepository
{
    private readonly string _key;

    public PendingRequestRepository(string email)
    {
        _key = email + "_PendingRequests";
    }

    public List<SyncRequest> Load()
    {
        string json = PlayerPrefs.GetString(_key, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return new List<SyncRequest>();
        }

        RequestList saved = JsonUtility.FromJson<RequestList>(json);
        return saved == null ? new List<SyncRequest>() : saved.Requests;
    }

    public void Save(List<SyncRequest> requests)
    {
        PlayerPrefs.SetString(_key, JsonUtility.ToJson(new RequestList(requests)));
        PlayerPrefs.Save();
    }

    public void Clear()
    {
        PlayerPrefs.DeleteKey(_key);
    }

    [Serializable]
    private class RequestList
    {
        [SerializeField] private List<SyncRequest> _requests;

        // JsonUtility가 읽을 때 쓰는 기본 생성자다.
        public RequestList()
            : this(new List<SyncRequest>())
        {
        }

        public RequestList(List<SyncRequest> requests)
        {
            _requests = requests;
        }

        public List<SyncRequest> Requests => _requests ?? new List<SyncRequest>();
    }
}
