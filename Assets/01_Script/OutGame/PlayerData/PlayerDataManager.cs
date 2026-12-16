using Cysharp.Threading.Tasks;

// 로그인에서 불러온 플레이어 데이터 저장소를 씬 전환 후에도 유지한다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private readonly PlayerDataRepository _repository = new();

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    public UniTask LoadAsync()
    {
        return _repository.LoadAsync();
    }

    public UniTask SaveAsync()
    {
        return _repository.SaveAsync();
    }
}
