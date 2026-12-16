using System;
using System.Globalization;
using UnityEngine;

// 서버에 보낼 수입, 구매, 지급 요청 하나를 요청 ID와 함께 담아 디스크에 보관할 수 있게 한다.
[Serializable]
public class SyncRequest
{
    private const string IncomePath = "/player/income";
    private const string PurchasePath = "/player/purchase";
    private const string CreditPath = "/player/credit";

    [SerializeField] private string _id;
    [SerializeField] private string _path;
    [SerializeField] private string _body;
    [SerializeField] private int _currencyType;
    [SerializeField] private double _amount;
    [SerializeField] private bool _isPurchase;

    public string Id => _id;
    public string Path => _path;
    public string Body => _body;
    public bool IsPurchase => _isPurchase;

    public static SyncRequest CreateIncome(double amount)
    {
        string body = "{\"_gold\":" + amount.ToString("R", CultureInfo.InvariantCulture) + "}";
        return Create(IncomePath, body, CurrencyType.Gold, amount, false);
    }

    public static SyncRequest CreatePurchase(UpgradeType type)
    {
        string body = "{\"_type\":" + (int)type + "}";
        return Create(PurchasePath, body, CurrencyType.Gold, 0d, true);
    }

    public static SyncRequest CreateCredit(CurrencyType type, double amount)
    {
        string body = "{\"_type\":" + (int)type + ",\"_amount\":" + amount.ToString("R", CultureInfo.InvariantCulture) + "}";
        return Create(CreditPath, body, type, amount, false);
    }

    // 서버에 아직 반영되지 않아 화면 잔액에만 더해 두는 금액이다.
    public double GetPendingAmount(CurrencyType type)
    {
        return _currencyType == (int)type ? _amount : 0d;
    }

    private static SyncRequest Create(string path, string body, CurrencyType type, double amount, bool isPurchase)
    {
        return new SyncRequest
        {
            _id = Guid.NewGuid().ToString("N"),
            _path = path,
            _body = body,
            _currencyType = (int)type,
            _amount = amount,
            _isPurchase = isPurchase,
        };
    }
}
