using System.Collections.Generic;
using UnityEngine;

public class ProjectileImpactResolver
{
    public void ResolveImpact(ProjectileStatsRuntime stats, ProjectileHitData hitData, Explosion explosionPrefab, AreaOfEffect aoePrefab)
    {
        if(stats.explosionRadius > 0 && stats.explosionDamage > 0)
        {
            ResolveExplosion(ExplosionSpawner.GetExplosionStats(stats), hitData, explosionPrefab, aoePrefab);
        }
        else
        {
            EnemyAffecter.ApplyDamage(stats.directDamage, hitData.Enemy);

            EnemyAffecter.ApplySlow(stats.slow, stats.slowDuration, hitData.Enemy);

            EnemyAffecter.ApplyDot(stats.dot, stats.dotDuration, hitData.Enemy);

            if (stats.aoeRadius > 0 && stats.aoeDuration > 0)
            {
                ResolveAoE(AoESpawner.GetAoEStats(stats), hitData, aoePrefab);
            }
        }
    }

    private void ResolveExplosion(ExplosionStats explosionStats, ProjectileHitData hitData, Explosion explosionPrefab, AreaOfEffect aoePrefab)
    {
        List<Enemy> enemies = ExplosionSpawner.CreateExplosion(explosionStats, hitData, explosionPrefab);

        if(enemies != null && enemies.Count > 0)
        {
            foreach (Enemy enemy in enemies)
            {
                EnemyAffecter.ApplyDamage(explosionStats.ExplosionDamage, enemy);

                EnemyAffecter.ApplySlow(explosionStats.Slow, explosionStats.SlowDuration, enemy);

                EnemyAffecter.ApplyDot(explosionStats.Dot, explosionStats.DotDuration, enemy);
            }
        }

        if(explosionStats.AoeRadius > 0 && explosionStats.AoeDuration > 0)
        {
            ResolveAoE(AoESpawner.GetAoEStats(explosionStats), hitData, aoePrefab);
        }
    }

    private void ResolveAoE(AoEStats aoeStats, ProjectileHitData hitData, AreaOfEffect aoePreab)
    {
        AoESpawner.CreateAoE(aoeStats, hitData, aoePreab);
    }
}