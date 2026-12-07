public interface IUpgradeRepository
{
    void Save(UpgradeType type, int level);
    int Load(UpgradeType type);
}
