public interface ICurrencyRepository
{
    void Save(Currency balance);
    Currency Load(CurrencyType type);
}