using System.Collections.Generic;
using UnityEngine;

public static class ExplosionSpawner
{
    private static PrefabPool explosionPool;

    //Returns enemys hitted by the explosion
    public static List<Enemy> CreateExplosion(ExplosionStats explosionStats, ProjectileHitData hitData, Explosion explosionPrefab)
    {
        if(explosionPool == null || explosionPool.Prefab != explosionPrefab.gameObject)
        {
            explosionPool = PoolingManager.Instance.GetPrefabPool(explosionPrefab);
        }

        Explosion explosion = (Explosion)explosionPool.Rent();

        explosion.transform.SetPositionAndRotation(hitData.ImpactPoint, Quaternion.identity);

        explosion.Initialize(explosionStats);

        List<Enemy> enemies = explosion.Explote();

        return enemies;
    }

    public static ExplosionStats GetExplosionStats(ProjectileStatsRuntime stats)
    {
        ExplosionStats explosionStats = new ExplosionStats
        {
            ExplosionRadius = stats.explosionRadius,
            ExplosionDamage = stats.explosionDamage,
            AoeRadius = stats.aoeRadius,
            AoeDuration = stats.aoeDuration,
            Slow = stats.slow,
            SlowDuration = stats.slowDuration,
            Dot = stats.dot,
            DotDuration = stats.dotDuration,
        };

        return explosionStats;
    }
}

public struct ExplosionStats
{
    public float ExplosionRadius;
    public float ExplosionDamage;
    public float AoeRadius;
    public float AoeDuration;
    public float Slow;
    public float SlowDuration;
    public float Dot;
    public float DotDuration;
}