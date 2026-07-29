public interface IScrewStorage
{
    int CurrentAmount { get; }

    int Capacity { get; }

    int Add(int amount);

    int Remove(int amount);
}