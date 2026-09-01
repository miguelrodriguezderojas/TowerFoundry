using UnityEngine;

//[System.Serializable]
[CreateAssetMenu(menuName = "Tower Foundry/Module Stats", fileName = "Stat")]
public class StatContribution : ScriptableObject
{
    public TurretStatType statType;

    public int flatValue;

    public float valueMultiplier;

    public WearEffect wearEffect;

    [HideInInspector]
    public BuiltModule source;

    public float GetWearMultiplier()
    {
        if (wearEffect == WearEffect.None)
            return 1f;

        return source.GetModuleWear() / 100f;
    }

    public int GetCurrentFlatValue()
    {
        return Mathf.RoundToInt(flatValue * GetWearMultiplier());
    }

    public float GetCurrentValueModifier()
    {
        return valueMultiplier * GetWearMultiplier();
    }
}

public enum WearEffect
{
    None,
    Linear
}

public enum TurretStatType
{
    Weight,
    MaxWeight,
    PowerGeneration,
    PowerConsumption,
    Range,
    RotationAngle,
    RotationSpeed,
    Precision,
    MaxDeviationAngle
}