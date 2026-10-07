using ProjectZima.PolygonModularTurretsPack;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretCombat
{
    private Turret turret;

    private TurretTargetFinder targetFinder;

    public TurretTargetFinder TargetFinder => targetFinder;

    private TurretAimer turretAimer;

    public TurretAimer TurretAimer => turretAimer;

    //private WeaponBuiltModule weaponBuiltModule;

    //public WeaponBuiltModule WeaponBuiltModule => weaponBuiltModule;

    //private FireBattery fireBattery;

    //public FireBattery FireBattery => fireBattery;

    private ProjectileVisual projectileVisual;

    private List<Transform> muzzleOrigins = new List<Transform>();

    private bool aimFloor = false;

    public bool combatActive => turret.GetTurretStatus() == TurretStatus.Active;

    private Enemy currentTarget;

    private TurretAttackCoverage coverage;

    private float nextEnemySearch;
    private const float EnemySearchInterval = 0.2f;

    public TurretCombat(Turret turret)
    {
        this.turret = turret;

        targetFinder = new TurretTargetFinder(TargetFinderMode.ClosestEnemy, turret.transform);
        turretAimer = new TurretAimer();

        coverage = turret.GetAttackCoverage();

        this.turret.OnTurretUpdated += HandleTurretUpdated;
    }

    public void Tick()
    {
        if (!combatActive)
            return;

        if (Time.time >= nextEnemySearch)
        {
            nextEnemySearch = Time.time + EnemySearchInterval;

            if (currentTarget == null)
            {
                currentTarget = targetFinder.AcquireNewTarget(coverage.Range, coverage.Angle);
                if (currentTarget != null)
                {
                    currentTarget.OnDead += HandleCurrentTargetDeath;
                }
            }
        } 
            
        bool targetAcquired = false;

        if (currentTarget != null)
        {
            Vector3 aimPoint = currentTarget.GetInterceptPosition(muzzleOrigins[0].position, turret.turretStats.GetStatOfType(TurretStatType.ProjectileSpeed).GetCurrentFloatValue(), aimFloor);

            turretAimer.SetAimPoint(aimPoint, turret.turretStats.GetStatOfType(TurretStatType.RotationSpeed).GetCurrentValue());
            turretAimer.Tick();

            targetAcquired = turretAimer.TargetLocked;
        }
        else
        {
            turretAimer.ClearAimPoint();
        }

        //fireBattery.Tick(targetAcquired, turret.turretStats.GetStatOfType(TurretStatType.Precision).GetCurrentValue(), turret.turretStats.GetStatOfType(TurretStatType.MaxDeviationAngle).GetCurrentValue());
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretAimer.SetRotators(rotators);
    }

    public void ResetModules()
    {
        turret.SetTurretStatus(TurretStatus.Available);

        turretAimer.ClearAimPoint();
        turretAimer.SetAimOrigin(null);
        turretAimer.SetRotators(new List<TurretRotator>());
    }

    private void HandleCurrentTargetDeath()
    {
        currentTarget.OnDead -= HandleCurrentTargetDeath;
        currentTarget = null;
    }

    private void HandleTurretUpdated()
    {
        coverage = turret.GetAttackCoverage();
    }

    public void SetProjectile(ProjectileVisual projectileVisual)
    {
        this.projectileVisual = projectileVisual;
    }

    public void AddMuzzleOrigins(List<Transform> muzzleOrigins)
    {
        if (muzzleOrigins == null || muzzleOrigins.Count <= 0)
            return;

        this.muzzleOrigins.AddRange(muzzleOrigins);
    }

    public void SetAimFloor(bool aimFloor)
    {
        this.aimFloor = aimFloor;
    }

    public void OnDrawGizmos()
    {
        if (turret == null || turret.turretStats == null)
            return;

        TurretAttackCoverage coverage = turret.GetAttackCoverage();
        // Alcance
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(coverage.Origin, coverage.Range);

        Vector3 origin = coverage.Origin;
        Vector3 forward = coverage.Forward;

        // Forward de referencia
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + forward * coverage.Range);

        // Límites izquierdo y derecho
        Vector3 leftLimit = coverage.LeftLimit;
        Vector3 rightLimit = coverage.RightLimit;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + leftLimit * coverage.Range);
        Gizmos.DrawLine(origin, origin + rightLimit * coverage.Range);
    }
}
