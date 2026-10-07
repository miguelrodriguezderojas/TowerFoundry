using UnityEngine;

//[System.Serializable]
[CreateAssetMenu(menuName = "Tower Foundry/Module Stats", fileName = "Stat")]
public class StatContribution : ScriptableObject
{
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
    Weight,
    MaxWeight,
    PowerGeneration,
    PowerConsumption,
    Range,
    RotationAngle,
    RotationSpeed,
    Precision,
    MaxDeviationAngle = 8,
    ShotsPerMinute = 9,
    ProjectileSpeed = 10,
    ProjectilePiercings = 11,
    DirectDamage = 12,
    ExplosionDamage = 13,
    ExplosionRadius = 14,
    DoTDamage = 15,
    DoTDuration = 16,
    SlowAmount = 17,
    SlowDuration = 18,
    StunDuration = 19
}