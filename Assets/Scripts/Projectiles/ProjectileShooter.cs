using UnityEngine;

public class ProjectileShooter
{
    private PrefabPool pool;

    public void SetProjectile(Projectile projectilePrefab, float shotsPerMinute, int projectilesPerShot, float projectileLifetime)
    {
        if(pool == null || pool.Prefab != projectilePrefab.gameObject)
        {
            pool = PoolingManager.Instance.GetPrefabPool(projectilePrefab);
        }
    }

    public void ClearProjectile()
    {
        pool = null;
    }

    public bool Fire(ProjectileStats projectileStats,Vector3 projectileOrigin, Vector3 projectileDirection, LayerMask targetLayers, Transform ignoredRoot = null, int projectilesPerShot = 1)
    {
        if (pool == null)
            return false;

        if (pool.Prefab == null)
            return false;

        Projectile shotProjectile = (Projectile)pool.Rent();

        shotProjectile.Initialize(projectileOrigin, projectileDirection, projectileStats);

        return true;
    }
}
