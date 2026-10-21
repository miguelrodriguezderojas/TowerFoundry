using UnityEngine;

public static class AoESpawner
{
    private static PrefabPool aoePool;

    public static void CreateAoE(AoEStats aoEStats, ProjectileHitData hitData, AreaOfEffect aoePrefab)
    {
        if(aoePool == null || aoePool.Prefab != aoePrefab.gameObject)
        {
            aoePool = PoolingManager.Instance.GetPrefabPool(aoePrefab);
        }

        AreaOfEffect areaOfEffect = (AreaOfEffect)aoePool.Rent();

        areaOfEffect.transform.position = hitData.ImpactPoint;

        areaOfEffect.InitializeAoE(aoEStats);
    }

    public static AoEStats GetAoEStats(ProjectileStatsRuntime stats)
    {
        AoEStats aoEStats = new AoEStats
        {
            Damage = stats.directDamage,
            AoERadius = stats.aoeRadius,
            AoEDuration = stats.aoeDuration,
            Slow = stats.slow,
            SlowDuration = stats.slowDuration,
            DoT = stats.dot,
            DoTDuration = stats.dotDuration,
        };

        return aoEStats;
    }

    public static AoEStats GetAoEStats(ExplosionStats stats)
    {
        AoEStats aoEStats = new AoEStats
        {
            Damage = stats.ExplosionDamage,
            AoERadius = stats.AoeRadius,
            AoEDuration = stats.AoeDuration,
            Slow = stats.Slow,
            SlowDuration = stats.SlowDuration,
            DoT = stats.Dot,
            DoTDuration = stats.DotDuration,
        };

        return aoEStats;
    }
}

[System.Serializable]
public struct AoEStats
{
    public float Damage;
    public float AoERadius;
    public float AoEDuration;
    public float Slow;
    public float SlowDuration;
    public float DoT;
    public float DoTDuration;
}