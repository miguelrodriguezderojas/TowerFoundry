using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent (typeof (ProjectilePool))]
[RequireComponent(typeof(MuzzleFlashPool))]
public abstract class WeaponBuiltModule : BuiltModule
{
    [SerializeField] protected List<Transform> muzzleOrigins;

    [SerializeField] protected Transform aimOrigin;

    [SerializeField] public ProjectileDefinition projectileDefinition;

    [SerializeField] public float shotsPerMinute = 60f;

    [SerializeField] public int projectilesPerShot = 1;

    [SerializeField] public bool aimFloor = false;

    protected ProjectilePool projectilePool;

    protected MuzzleFlashPool muzzleFlashPool;

    public virtual bool IsBusy => false;

    protected bool attackingTarget = false;

    [SerializeField]
    public PooledMuzzleFlash muzzleFlashVFX;

    public float CurrentShotInterval
    {
        get
        {
            return (60f / shotsPerMinute) / CadenceMultiplier;
        }
    }

    public float CadenceMultiplier { get; private set; } = 1f;

    public void SetCadenceMultiplier(float multiplier)
    {
        CadenceMultiplier = Mathf.Max(0.01f, multiplier);
    }

    protected virtual void Start()
    {
        projectilePool = GetComponent<ProjectilePool>();

        projectilePool.CreatePool(this);

        if(muzzleFlashVFX != null)
        {
            muzzleFlashPool = GetComponent<MuzzleFlashPool>();

            muzzleFlashPool.CreatePool(this);
        }
    }

    public abstract void Initialize(Turret turret);

    public bool Fire()
    {
        if (IsBusy)
            return false;

        return Shoot();
    }

    public virtual void SetAttackingTarget(bool attackingTarget)
    {
        this.attackingTarget = attackingTarget;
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

        Projectile projectileComponent = projectile.GetComponent<Projectile>();

        if (projectileComponent != null)
            projectileComponent.Initialize(direction);
    }

    public ParticleSystem GetMuzzleFlashVFX()
    {
        return muzzleFlashVFX.gameObject.GetComponent<ParticleSystem>();
    }

    public int GetMuzzlesCount()
    {
        return muzzleOrigins.Count;
    }

    public override void InitializeTurret(Turret turret)
    {
        turret.SetWeaponModule(this);
    }
}
