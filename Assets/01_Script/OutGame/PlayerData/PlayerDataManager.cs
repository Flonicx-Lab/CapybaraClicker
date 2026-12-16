// 플레이어 데이터 저장소를 보관하고 재화와 업그레이드에 제공한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    private void Awake()
    {
        base.Awake();
        _repository = new PlayerDataRepository();

        DontDestroyOnLoad(gameObject);
    }
}
