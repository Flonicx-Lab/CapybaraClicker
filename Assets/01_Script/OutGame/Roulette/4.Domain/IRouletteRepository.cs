public interface IRouletteRepository
{
    void Save(IReadOnlyRoulette roulette);
    Roulette Load();
}
