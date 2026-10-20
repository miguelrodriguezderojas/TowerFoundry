using UnityEngine;

public class ProjectileShooter
{
    private PrefabPool projectilePool;

    private PrefabPool muzzleFlashPool;

    private PrefabPool impactVfxPool;

    private float projectileLifetime;

    public void SetProjectile(ProjectileVisual projectileVisual, float shotsPerMinute, int projectilesPerShot, float projectileLifetime)
    {
        if(projectilePool == null || projectilePool.Prefab != projectileVisual.BulletPrefab.gameObject)
        {
            projectilePool = PoolingManager.Instance.GetPrefabPool(projectileVisual.BulletPrefab);
        }

        if(muzzleFlashPool == null || muzzleFlashPool.Prefab != projectileVisual.MuzzleFlashVfx.gameObject)
        {
            muzzleFlashPool = PoolingManager.Instance.GetPrefabPool(projectileVisual.MuzzleFlashVfx);
        }

        if(impactVfxPool == null || impactVfxPool.Prefab != projectileVisual.ImpactPrefab.gameObject)
        {
            impactVfxPool = PoolingManager.Instance.GetPrefabPool(projectileVisual.ImpactPrefab);
        }

        if (this.projectileLifetime != projectileLifetime)
            this.projectileLifetime = projectileLifetime;
    }

    public void ClearProjectile()
    {
        projectilePool = null;
    }

    public bool Fire(ProjectileStats projectileStats, Transform muzzleOrigin, LayerMask targetLayers, Transform ignoredRoot = null, int projectilesPerShot = 1)
    {
        if (projectilePool == null)
            return false;

        if (projectilePool.Prefab == null)
            return false;

        Projectile shotProjectile = (Projectile)projectilePool.Rent();

        shotProjectile.Initialize(muzzleOrigin.position, muzzleOrigin.forward, projectileStats, impactVfxPool, projectileLifetime);

        PoolableParticleSystem muzzleFlashVfx = (PoolableParticleSystem)muzzleFlashPool.Rent();

        muzzleFlashVfx.Play(muzzleOrigin.position, muzzleOrigin.rotation, muzzleOrigin.localScale);

        return true;
    }
}
