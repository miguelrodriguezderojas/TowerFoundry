using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponBuiltModule : BuiltModule
{
    [SerializeField] protected Transform muzzleOrigin;

    [SerializeField] public ProjectileDefinition projectileDefinition;

    [SerializeField] public float shotsPerMinute = 60f;

    private float nextShootTime;

    [SerializeField]
    protected ProjectilePool projectilePool;

    protected virtual void Awake()
    {
        projectilePool.CreatePool(this);
    }

    public bool CanShoot()
    {
        return Time.time >= nextShootTime;
    }

    public bool TryShoot(Enemy target)
    {
        if (!CanShoot())
            return false;

        nextShootTime = Time.time + (60f / shotsPerMinute);

        Shoot(target);

        return true;
    }

    protected abstract void Shoot(Enemy target);

    public Transform GetMuzzleOrigin()
    {
        return muzzleOrigin;
    }
}
