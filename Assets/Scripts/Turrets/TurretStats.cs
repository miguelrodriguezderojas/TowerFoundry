public class TurretStats
{
    public int CurrentWeight;

    public int MaxWeight;

    public int PowerGeneration;

    public int PowerConsumption;

    public int Range;

    public int RotationAngle;

    public int RotationSpeed;

    public void ResetStats()
    {
        CurrentWeight = 0;
        MaxWeight = 0;
        PowerGeneration = 0;
        PowerConsumption = 0;
        Range = 0;
        RotationAngle = 0;
        RotationSpeed = 0;
    }
}