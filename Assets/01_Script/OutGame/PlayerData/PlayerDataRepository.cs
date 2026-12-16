// 플레이어 데이터에 재화 잔액과 업그레이드 레벨을 보관한다.
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private readonly PlayerData _data = new();

    public void Save(Currency balance)
    {
        _data.currencies[balance.Type] = balance.Amount;
    }

    public Currency Load(CurrencyType type)
    {
        _data.currencies.TryGetValue(type, out double balance);
        return new Currency(type, balance);
    }

    public void Save(Upgrade upgrade)
    {
        _data.upgrades[upgrade.Type] = upgrade.Level;
    }

    public int Load(UpgradeType type)
    {
        _data.upgrades.TryGetValue(type, out int level);
        return level;
    }
}
