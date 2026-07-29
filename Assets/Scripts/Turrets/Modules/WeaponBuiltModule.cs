using UnityEngine;

public abstract class WeaponBuiltModule : BuiltModule
{
    [SerializeField] protected Transform muzzleOrigin;

    [SerializeField] protected GameObject projectile;

    [SerializeField] protected float shotsPerMinute = 60f;

    private float nextShootTime;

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
