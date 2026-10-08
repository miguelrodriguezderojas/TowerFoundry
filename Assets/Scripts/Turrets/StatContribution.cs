using UnityEngine;

//[System.Serializable]
[CreateAssetMenu(menuName = "Tower Foundry/Module Stats", fileName = "Stat")]
public class StatContribution : ScriptableObject
{
    /// <summary>
    /// Defines a sinfle module stat contribution to the total output
    /// Also can calcule the contribution affected by it´s own wear
    /// </summary>

    public TurretStatType statType;

    public float flatValue;

    public float valueMultiplier;

    public WearEffect wearEffect;

    public float GetWearMultiplier(TurretModule turretModule)
    {
        if (wearEffect == WearEffect.None)
            return 1f;

        return turretModule.GetModuleWear() / 100f;
    }

    public int GetCurrentFlatValue(TurretModule turretModule)
    {
        return Mathf.RoundToInt(GetCurrentFlatAmount(turretModule));
    }

    public float GetCurrentFlatAmount(TurretModule turretModule) 
    { 
        return flatValue * GetWearMultiplier(turretModule); 
    }

    public float GetCurrentValueModifier(TurretModule turretModule)
    {
        return valueMultiplier * GetWearMultiplier(turretModule);
    }
}

public enum WearEffect
{
    None,
    Linear
}

public enum TurretStatType
{
    Weight = 0,
    MaxWeight = 1,
    PowerGeneration = 2,
    PowerConsumption = 3,
    Range = 4,
    RotationAngle = 5,
    RotationSpeed = 6,
    Precision = 7,
    MaxDeviationAngle = 8,
    ShotsPerMinute = 9,
    ProjectileSpeed = 10,
    ProjectilePower = 11,
    ProjectileSize = 12
}