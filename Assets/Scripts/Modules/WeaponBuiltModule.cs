using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MuzzleFlashPool))]
public abstract class WeaponBuiltModule : MonoBehaviour
{
    //[SerializeField] protected List<Transform> muzzleOrigins;
    //[SerializeField] protected Transform aimOrigin;
    //public ProjectileDefinition projectileDefinition;
    //public int projectilesPerShot = 1;
    //public bool aimFloor;
    //public LayerMask targetLayers = 1 << 8;
    //public PooledMuzzleFlash muzzleFlashVFX;
    //protected MuzzleFlashPool muzzleFlashPool;
    //private readonly ProjectileShooter shooter = new();
    //protected bool attackingTarget;
    //public virtual bool IsBusy => false;
    //public event Action OnWeaponFire;
    //public float CadenceMultiplier { get; private set; } = 1f;
    //public float ShotsPerMinute => CurrentFireStats.shotsPerMinute;
    //public WeaponFireStats CurrentFireStats
    //{
    //    get
    //    {
    //        var turret = Instance.MountedTurret;
    //        if (turret == null) return default;
    //        var stats = TurretWeaponStats.Capture(turret.turretStats);
    //        stats.shotsPerMinute *= CadenceMultiplier;
    //        return stats;
    //    }
    //}
    //public float CurrentShotInterval => ShotsPerMinute > 0f ? 60f / ShotsPerMinute : float.PositiveInfinity;
    //public void SetCadenceMultiplier(float multiplier) => CadenceMultiplier = Mathf.Max(0.01f, multiplier);
    //protected virtual void Start() { }

    //private void EnsurePools()
    //{
    //    if (muzzleFlashPool != null || muzzleFlashVFX == null) return;
    //    muzzleFlashPool = GetComponent<MuzzleFlashPool>();
    //    muzzleFlashPool.CreatePool(this);
    //}

    //public override void DetachFromTurret()
    //{
    //    SetAttackingTarget(false);
    //    StopAllCoroutines();
    //    SetCadenceMultiplier(1f);
    //    shooter.Dispose();
    //}

    //protected virtual void OnDestroy() => shooter.Dispose();
    //public abstract void Initialize(Turret turret);

    //public bool Fire(float precision, float maxDeviationAngle)
    //{
    //    if (Instance.State != ModuleState.Mounted || IsBusy || !CurrentFireStats.CanFire ||
    //        projectileDefinition == null || projectileDefinition.projectilePrefab == null) return false;
    //    EnsurePools();
    //    bool fired = Shoot(precision, maxDeviationAngle);
    //    if (fired) OnWeaponFire?.Invoke();
    //    return fired;
    //}

    //public virtual void SetAttackingTarget(bool value) => attackingTarget = value;
    //protected abstract bool Shoot(float precision, float maxDeviationAngle);
    //public List<Transform> GetMuzzleOrigin() => muzzleOrigins;
    //public Transform GetAimOrigin() => aimOrigin;

    //protected bool InitializeBullet(Vector3 position, Vector3 direction, float precision, float maxDeviationAngle)
    //{
    //    var turret = Instance.MountedTurret;
    //    if (turret == null) return false;
    //    var finalDirection = CalculatePrecisionOffset(precision, maxDeviationAngle) * direction;
    //    return shooter.Fire(projectileDefinition, CurrentFireStats,
    //        turret.CombatCapabilities.HitTypes, turret.CombatCapabilities.HitEffects,
    //        position, finalDirection, targetLayers, turret.transform, Mathf.Max(projectilesPerShot, muzzleOrigins.Count));
    //}

    //public ParticleSystem GetMuzzleFlashVFX() => muzzleFlashVFX.GetComponent<ParticleSystem>();
    //public int GetMuzzlesCount() => muzzleOrigins.Count;
    //public override void InitializeTurret(Turret turret) => turret.SetWeaponModule(this);

    //private Quaternion CalculatePrecisionOffset(float precision, float maxDeviationAngle)
    //{
    //    float deviationAngle = maxDeviationAngle * (1f - Mathf.Clamp(precision, 0f, 100f) / 100f);
    //    if (deviationAngle <= 0f) return Quaternion.identity;
    //    Vector2 point = UnityEngine.Random.insideUnitCircle;
    //    return Quaternion.AngleAxis(point.magnitude * deviationAngle, new Vector3(-point.y, point.x, 0f).normalized);
    //}

    //protected void PlayShotSfx(Transform muzzle)
    //{
    //    SoundDefinition shotSfx = GetModuleDefinition().shotSfx;

    //    if (shotSfx != null)
    //    {
    //        AudioManager.Instance.Play(shotSfx, muzzle.position);
    //    }
    //}
}
