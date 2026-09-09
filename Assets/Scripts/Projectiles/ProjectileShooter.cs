using System.Collections.Generic;
using UnityEngine;

public sealed class ProjectileShooter
{
    private ProjectilePool pool;

    public bool Fire(ProjectileDefinition definition, WeaponFireStats stats,
        IEnumerable<HitType> types, IEnumerable<HitEffect> effects,
        Vector3 position, Vector3 direction, LayerMask targetLayers,
        Transform ignoredRoot = null, int projectilesPerShot = 1)
    {
        if (definition == null || definition.projectilePrefab == null || !stats.CanFire || direction.sqrMagnitude < 0.0001f)
            return false;
        if (pool == null || pool.Prefab != definition.projectilePrefab)
        {
            Dispose();
            pool = ProjectilePool.Create(definition.projectilePrefab, stats.shotsPerMinute,
                projectilesPerShot, stats.ProjectileLifetime);
        }
        var data = new ProjectileRuntimeData(stats, types, effects, definition.impactPrefab, targetLayers);
        pool.GetProjectile().Initialize(position, direction.normalized, data, ignoredRoot);
        return true;
    }

    public void Dispose()
    {
        if (pool != null) pool.Retire();
        pool = null;
    }
}
