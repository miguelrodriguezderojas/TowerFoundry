using UnityEngine;

// This adapter is the only conversion from turret statistics to shared firing data.
public static class TurretWeaponStats
{
    public static WeaponFireStats Capture(TurretStats stats)
    {
        float Value(TurretStatType type) => stats.GetStatOfType(type).GetCurrentFloatValue();
        return new WeaponFireStats
        {
            shotsPerMinute = Value(TurretStatType.ShotsPerMinute),
            range = Value(TurretStatType.Range),
            projectileSpeed = Value(TurretStatType.ProjectileSpeed),
            projectilePiercings = Mathf.Max(0, Mathf.RoundToInt(Value(TurretStatType.ProjectilePiercings))),
            directDamage = Value(TurretStatType.DirectDamage),
            explosionDamage = Value(TurretStatType.ExplosionDamage),
            explosionRadius = Value(TurretStatType.ExplosionRadius),
            dotDamage = Value(TurretStatType.DoTDamage),
            dotDuration = Value(TurretStatType.DoTDuration),
            slowAmount = Mathf.Clamp01(Value(TurretStatType.SlowAmount)),
            slowDuration = Value(TurretStatType.SlowDuration),
            stunDuration = Value(TurretStatType.StunDuration)
        };
    }
}
