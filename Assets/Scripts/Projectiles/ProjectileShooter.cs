using UnityEngine;

public class ProjectileShooter
{
    private ProjectilePool pool;

    public void SetProjectile(Projectile projectilePrefab, float shotsPerMinute, int projectilesPerShot, float projectileLifetime)
    {
        if (pool != null && pool.Prefab != projectilePrefab)
            ClearPreviousPool();

        if (pool == null)
            CreateNewPool(projectilePrefab, shotsPerMinute, projectilesPerShot, projectileLifetime);
    }

    public void ClearProjectile()
    {
        ClearPreviousPool();
    }

    public bool Fire(ProjectileStats projectileStats,Vector3 projectileOrigin, Vector3 projectileDirection, LayerMask targetLayers, Transform ignoredRoot = null, int projectilesPerShot = 1)
    {
        if (pool == null)
            return false;

        if (pool.Prefab == null)
            return false;

        Projectile shotProjectile = pool.GetProjectile();

        shotProjectile.Initialize(projectileOrigin, projectileDirection, projectileStats);

        return true;
    }

    private void CreateNewPool(Projectile projectilePrefab, float shotsPerMinute, int projectilesPerShot, float projectileLifetime)
    {
        pool = ProjectilePool.Create(projectilePrefab, shotsPerMinute, projectilesPerShot, projectileLifetime);
    }

    private void ClearPreviousPool()
    {
        if (pool != null)
            pool.Retire();

        pool = null;
    }
}
