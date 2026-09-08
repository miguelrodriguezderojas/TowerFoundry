using UnityEngine;

//[System.Serializable]
[CreateAssetMenu(menuName = "Tower Foundry/Module Stats", fileName = "Stat")]
public class StatContribution : ScriptableObject
{
    public TurretStatType statType;

    public int flatValue;

    public float valueMultiplier;

    public WearEffect wearEffect;

    public float GetWearMultiplier(BuiltModule source)
    {
        if (wearEffect == WearEffect.None)
            return 1f;

        return source.GetModuleWear() / 100f;
    }

    public int GetCurrentFlatValue(BuiltModule source)
    {
        return Mathf.RoundToInt(flatValue * GetWearMultiplier(source));
    }

    public float GetCurrentValueModifier(BuiltModule source)
    {
        return valueMultiplier * GetWearMultiplier(source);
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