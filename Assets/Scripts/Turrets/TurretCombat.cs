using ProjectZima.PolygonModularTurretsPack;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class TurretCombat
{
    private Turret turret;

    //Providers

    private TurretTargetFinder targetFinder;

    public TurretTargetFinder TargetFinder => targetFinder;

    private TurretAimer turretAimer;

    public TurretAimer TurretAimer => turretAimer;

    private TurretFireProvider turretFireProvider;

    private ProjectileShooter projectileShooter;

    private List<Transform> muzzleOrigins = new List<Transform>();

    private TurretAttackCoverage coverage;

    //Logic
    private bool aimFloor = false;

    public bool combatActive => turret.GetTurretStatus() == TurretStatus.Active;

    private Enemy currentTarget;

    private float nextEnemySearch;

    private const float EnemySearchInterval = 0.2f;

    private bool shotPending = false;

    private ProjectileStats projectilesStats;

    private bool inCombat = false;

    public bool InCombat => inCombat;

    public event Action OnShotPerformed;

    public TurretCombat(Turret turret)
    {
        this.turret = turret;

        targetFinder = new TurretTargetFinder(TargetFinderMode.ClosestEnemy, turret.transform);
        turretAimer = new TurretAimer();

        coverage = turret.GetAttackCoverage();

        turretFireProvider = new TurretFireProvider();

        projectileShooter = new ProjectileShooter();

        turretFireProvider.OnShot += HandleShotRequest;

        this.turret.OnModuleInstalled += HandleModuleInstalled;
        this.turret.OnModuleUninstalled += HandleModuleUninstalled;
    }

    public void Tick()
    {
        if (!combatActive)
            return;

        if (Time.time >= nextEnemySearch)
        {
            nextEnemySearch = Time.time + EnemySearchInterval;

            FindNewTarget();
        } 
            
        if (currentTarget != null)
        {
            if (!inCombat)
                inCombat = true;

            Vector3 aimPoint = currentTarget.GetInterceptPosition(muzzleOrigins[0].position, turret.turretStats.GetStatOfType(TurretStatType.ProjectileSpeed).GetCurrentFloatValue(), aimFloor);

            turretAimer.SetAimPoint(aimPoint, turret.turretStats.GetStatOfType(TurretStatType.RotationSpeed).GetCurrentValue());
            turretAimer.Tick();

            //Actualmente sigue disparando aunque no tenga al target locked, habria que posponer el disparo 
            turretFireProvider.Tick();

            if(turretAimer.TargetLocked && shotPending)
            {
                PerformShot();
            }
        }
        else
        {
            turretAimer.ClearAimPoint();

            if(inCombat)
                inCombat = false;
        }

        
    }

    private void FindNewTarget()
    {
        if (currentTarget != null)
        {
            currentTarget.OnDead -= HandleCurrentTargetDeath;
        }

        currentTarget = targetFinder.AcquireNewTarget(coverage.Range, coverage.Angle);

        if (currentTarget != null)
        {
            currentTarget.OnDead += HandleCurrentTargetDeath;
        }
    }

    private void HandleShotRequest()
    {
        shotPending = true;   
    }

    private void PerformShot()
    {
        bool shot = projectileShooter.Fire(projectilesStats, muzzleOrigins[0].position, muzzleOrigins[0].forward, 0);

        shotPending = false;

        if (shot)
            OnShotPerformed?.Invoke();
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretAimer.SetRotators(rotators);
    }

    public void ClearTurretRotators()
    {
        turretAimer.ClearRotators();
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

    private void HandleModuleInstalled()
    {
        UpdateTurretCoverage();
        UpdateProjectileStats();
    }

    private void HandleModuleUninstalled()
    {
        UpdateTurretCoverage();
        UpdateProjectileStats();
    }

    private void UpdateTurretCoverage()
    {
        coverage = turret.GetAttackCoverage();
    }

    private void UpdateProjectileStats()
    {
        projectilesStats = ProjectileStatsFactory.GetProjectileStats(turret.turretStats, turret.projectileEffects);
    }

    public void SetProjectile(ProjectileVisual projectileVisual)
    {
        float lifetime = turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentFloatValue() / turret.turretStats.GetStatOfType(TurretStatType.ProjectileSpeed).GetCurrentFloatValue();

        projectileShooter.SetProjectile(projectileVisual.BulletPrefab, turret.turretStats.GetStatOfType(TurretStatType.ShotsPerMinute).GetCurrentFloatValue(), 1, lifetime);
    }

    public void ClearProjectile()
    {
        projectileShooter.ClearProjectile();
    }

    public void AddMuzzleOrigins(List<Transform> muzzleOrigins)
    {
        if (muzzleOrigins == null || muzzleOrigins.Count <= 0)
            return;

        this.muzzleOrigins.AddRange(muzzleOrigins);
    }

    public void ClearMuzzleOrigins()
    {
        muzzleOrigins.Clear();
    }

    public void SetAimFloor(bool aimFloor)
    {
        this.aimFloor = aimFloor;
    }

    public void SetAimOrigin(Transform aimOrigin)
    {
        turretAimer.SetAimOrigin(aimOrigin);
    }

    public void ClearAimOrigin()
    {
        turretAimer.ClearAimOrigin();
    }

    public void SetShotsPerMinute(float shotsPerMinute)
    {
        turretFireProvider.ShotsPerMinute = shotsPerMinute;
    }

    public void SetFireType(TurretFireType fireType)
    {
        turretFireProvider.FireType = fireType;
    }

    public void ClearFireType()
    {
        turretFireProvider.FireType = TurretFireType.None;
    }

    public void SetFireMode(TurretFireMode fireMode)
    {
        turretFireProvider.FireMode = fireMode;
    }

    public void ClearFireMode()
    {
        turretFireProvider.FireMode = TurretFireMode.None;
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
