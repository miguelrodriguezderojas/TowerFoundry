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

    public event Action OnWeaponFire;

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
    }

    private void EnsurePools()
    {
        if (projectilePool != null) return;
        projectilePool = GetComponent<ProjectilePool>();

        projectilePool.CreatePool(this);

        if(muzzleFlashVFX != null)
        {
            muzzleFlashPool = GetComponent<MuzzleFlashPool>();

            muzzleFlashPool.CreatePool(this);
        }
    }

    public override void DetachFromTurret()
    {
        SetAttackingTarget(false);
        StopAllCoroutines();
        SetCadenceMultiplier(1f);
    }

    public abstract void Initialize(Turret turret);

    public bool Fire(float precision, float maxDeviationAngle)
    {
        if (Instance.State != ModuleState.Mounted || IsBusy)
            return false;

        EnsurePools();
        OnWeaponFire?.Invoke();

        return Shoot(precision, maxDeviationAngle);
    }

    public virtual void SetAttackingTarget(bool attackingTarget)
    {
        this.attackingTarget = attackingTarget;
    }

    protected abstract bool Shoot(float precision, float maxDeviationAngle);

    public List<Transform> GetMuzzleOrigin()
    {
        return muzzleOrigins;
    }

    public Transform GetAimOrigin()
    {
        return aimOrigin;
    }

    protected void InitializeBullet(Vector3 position, Vector3 direction, float precision, float maxDeviationAngle)
    {
        Quaternion offset = CalculatePrecisionOffset(precision, maxDeviationAngle);

        Vector3 finalDirection = offset * direction;

        Projectile projectile = projectilePool.GetProjectile();

        projectile.transform.SetPositionAndRotation(position, Quaternion.LookRotation(finalDirection));

        Projectile projectileComponent = projectile.GetComponent<Projectile>();

        if (projectileComponent != null)
            projectileComponent.Initialize(finalDirection);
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

    private Quaternion CalculatePrecisionOffset(float precision, float maxDeviationAngle)
    {
        precision = Mathf.Clamp(precision, 0f, 100f);

        float deviationAngle = maxDeviationAngle * (1f - precision / 100f);

        if (deviationAngle <= 0f)
            return Quaternion.identity;

        Vector2 randomPoint = UnityEngine.Random.insideUnitCircle;

        float angle = randomPoint.magnitude * deviationAngle;

        return Quaternion.AngleAxis(
            angle,
            new Vector3(-randomPoint.y, randomPoint.x, 0f).normalized);
    }
}
