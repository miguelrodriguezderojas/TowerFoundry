public interface IScrewStorage
{
    int CurrentAmount { get; }

    void Add(int amount);

    int Remove(int amount);

    bool CanAfford(int amount);
}