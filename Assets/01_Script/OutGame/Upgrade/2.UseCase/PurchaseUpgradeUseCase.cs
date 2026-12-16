using Cysharp.Threading.Tasks;

// 시나리오
// "돈으로 업그레이드를 산다" 처럼 여러 도메인들이 협력해서 뭔가 작업을 하는 책임

public class PurchaseUpgradeUseCase
{
    public bool CanExecute(UpgradeType type)
    {
        if (!PlayerDataManager.Instance.IsAvailable || PlayerDataManager.Instance.Sync.IsPurchasePending)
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

    // 잔액 차감과 레벨 상승은 서버가 판정하므로, 서버 응답이 화면에 반영된 뒤에 성공을 돌려준다.
    public async UniTask<bool> ExecuteAsync(UpgradeType type)
    {
        if (!CanExecute(type))
        {
            return false;
        }

        if (!await PlayerDataManager.Instance.Sync.PurchaseAsync(type))
        {
            return false;
        }

        QuestManager.Instance.Record(QuestType.UpgradePurchase, 1d);
        return true;
    }
}
