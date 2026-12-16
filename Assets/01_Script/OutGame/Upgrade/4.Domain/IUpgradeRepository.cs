public interface IUpgradeRepository
{
    void Save(Upgrade upgrade);
    int Load(UpgradeType type);
}