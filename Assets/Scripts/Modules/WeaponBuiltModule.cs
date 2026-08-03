using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponBuiltModule : BuiltModule
{
    [SerializeField] protected List<Transform> muzzleOrigins;

    [SerializeField] protected Transform aimOrigin;

    [SerializeField] public ProjectileDefinition projectileDefinition;

    [SerializeField] public float shotsPerMinute = 60f;

    [SerializeField] public int projectilesPerShot = 1;

    [SerializeField] public bool aimFloor = false;

    //private float nextShootTime;

    [SerializeField]
    protected ProjectilePool projectilePool;

    public float ShotInterval
    {
        get
        {
            return 60f / shotsPerMinute;
        }
    }

    protected virtual void Start()
    {
        projectilePool.CreatePool(this);
    }

    //public bool CanShoot()
    //{
    //    return Time.time >= nextShootTime;
    //}

    //public bool TryShoot()
    //{
    //    if (!CanShoot())
    //        return false;

    //    nextShootTime = Time.time + (60f / shotsPerMinute);

    //    Shoot();

    //    return true;
    //}

    public bool Fire()
    {
        return Shoot();
    }

    protected abstract bool Shoot();

    public List<Transform> GetMuzzleOrigin()
    {
        return muzzleOrigins;
    }

    public Transform GetAimOrigin()
    {
        return aimOrigin;
    }

    protected void InitializeBullet(Vector3 position, Vector3 direction)
    {
        Projectile projectile = projectilePool.GetProjectile();

        projectile.transform.position = position;
        projectile.transform.forward = direction;

        Bullet projectileComponent = projectile.GetComponent<Bullet>();

        if (projectileComponent != null)
            projectileComponent.Initialize(direction);
    }
}
