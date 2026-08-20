using UnityEngine;

public class TurretStats
{
    public int CurrentWeight;

    public int MaxWeight;

    public int PowerGeneration;

    public int PowerConsumption;

    public int RangeFlat;

    public float RangeModifier;

    public int Range
    {
        get
        {
            return Mathf.RoundToInt(
                RangeFlat * (1f + RangeModifier)
            );
        }
    }

    public int CalculateRange(int baseRange)
    {
        float result = baseRange + RangeFlat;
        result *= 1f + RangeModifier;

        return Mathf.RoundToInt(result);
    }

    public int RotationAngle;

    public int RotationSpeed;

    public void ResetStats()
    {
        CurrentWeight = 0;
        MaxWeight = 0;
        PowerGeneration = 0;
        PowerConsumption = 0;
        RangeFlat = 0;
        RangeModifier = 0;
        RotationAngle = 0;
        RotationSpeed = 0;
    }
}