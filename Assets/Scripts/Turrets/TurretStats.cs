public class TurretStats
{
    public int CurrentWeight;

    public int MaxWeight;

    public int PowerGeneration;

    public int PowerConsumption;

    public float Damage;

    public float FireRate;

    public int Range;

    public void ResetStats()
    {
        CurrentWeight = 0;
        MaxWeight = 0;
        PowerGeneration = 0;
        PowerConsumption = 0;
        Damage = 0;
        FireRate = 0;
        Range = 0;
    }
}