using System.Collections.Generic;

// 서버와 주고받을 재화 잔액과 업그레이드 레벨을 보관한다.
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, int> upgrades = new();
}
