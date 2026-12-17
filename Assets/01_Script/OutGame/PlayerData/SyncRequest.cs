using System;
using System.Globalization;
using UnityEngine;

// 서버에 보낼 요청 하나를 요청 ID와 함께 담아 디스크에 보관할 수 있게 한다.
[Serializable]
public class SyncRequest
{
    private const string IncomePath = "/player/income";

    [SerializeField] private string _id;
    [SerializeField] private string _path;
    [SerializeField] private string _body;
    [SerializeField] private double _gold; // 서버에 아직 반영되지 않아 화면에만 더해 둔 골드
    [SerializeField] private double _clicks; // 서버에 아직 반영되지 않은 수동 클릭 수
    [SerializeField] private bool _isCommand;

    public string Id => _id;
    public string Path => _path;
    public string Body => _body;
    public double Gold => _gold;
    public double Clicks => _clicks;
    public bool IsCommand => _isCommand;

    public static SyncRequest CreateIncome(double gold, int clicks)
    {
        string body = "{\"_gold\":" + gold.ToString("R", CultureInfo.InvariantCulture) + ",\"_clicks\":" + clicks + "}";
        return new SyncRequest { _id = CreateId(), _path = IncomePath, _body = body, _gold = gold, _clicks = clicks };
    }

    // 구매와 수령처럼 서버 응답을 받아야 화면이 바뀌는 요청이다.
    public static SyncRequest CreateCommand(string path, string body)
    {
        return new SyncRequest { _id = CreateId(), _path = path, _body = body, _isCommand = true };
    }

    private static string CreateId()
    {
        return Guid.NewGuid().ToString("N");
    }
}
