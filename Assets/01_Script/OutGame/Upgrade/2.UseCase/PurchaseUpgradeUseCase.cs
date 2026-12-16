// 시나리오
// "돈으로 업그레이드를 산다" 처럼 여러 도메인들이 협력해서 뭔가 작업을 하는 책임

public class PurchaseUpgradeUseCase
{
    public bool CanExecute(UpgradeType type)
    {
        if (!PlayerDataManager.Instance.IsAvailable)
        {
            return false;
        }

        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(type);

        if (upgrade.IsMaxLevel)
        {
            return false;
        }

        Currency cost = upgrade.CurrentCost;

        return CurrencyManager.Instance.Get(cost.Type) >= cost.Amount;
    }

    public bool Execute(UpgradeType type)
    {
        if (!CanExecute(type))
        {
            return false;
        }

        Currency cost = UpgradeManager.Instance.Get(type).CurrentCost;

        if (!CurrencyManager.Instance.TrySpend(cost.Type, cost.Amount))
        {
            return false;
        }

        if (!UpgradeManager.Instance.TryLevelUp(type))
        {
            return false;
        }

        QuestManager.Instance.Record(QuestType.UpgradePurchase, 1d);
        return true;
    }
}
