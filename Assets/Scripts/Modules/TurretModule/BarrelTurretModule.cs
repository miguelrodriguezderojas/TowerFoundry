using System;
using System.Collections.Generic;
using UnityEngine;

public class BarrelTurretModule : TurretModule
{
    [Header("Muzzle Origins")]
    [SerializeField]
    private List<Transform> muzzleOrigins = new List<Transform>();

    [Header("Aim Origin")]
    [SerializeField]
    private Transform aimOrigin;

    public BarrelModuleDefinition BarrelModuleDefinition => (BarrelModuleDefinition)ModuleDefinition;

    public event Action OnShotPerformed;

    public event Action<float> OnShotsPerMinuteUpdated;

    public override void InitializeTurret(Turret turret)
    {
        SetMuzzleOrigins(turret);
        SetAimOrigin(turret);
        SetProjectileVisual(turret);
        SetTurretFireType(turret);

        turret.OnShotPerformed += HandleShotPerformed;
        turret.OnShotsPerMinuteUpdated += HandleShotsPerMinuteUpdated;
    }

    public override void RemoveFromTurret(Turret turret)
    {
        RemoveMuzzleOrigins(turret);
        ClearAimOrigin(turret);
        ClearProjectileVisual(turret);
        ClearTurretFireType(turret);

        turret.OnShotPerformed -= HandleShotPerformed;
        turret.OnShotsPerMinuteUpdated -= HandleShotsPerMinuteUpdated;
    }

    private void SetMuzzleOrigins(Turret turret)
    {
        if (muzzleOrigins == null || muzzleOrigins.Count <= 0)
            return;

        turret.AddMuzzleOrigins(muzzleOrigins);
    }

    private void RemoveMuzzleOrigins(Turret turret)
    {
        if (muzzleOrigins == null || muzzleOrigins.Count <= 0)
            return;

        turret.ClearMuzzleOrigins();
    }

    private void SetAimOrigin(Turret turret)
    {
        turret.SetAimOrigin(aimOrigin);
    }

    private void ClearAimOrigin(Turret turret)
    {
        turret.ClearAimOrigin();
    }

    private void SetProjectileVisual(Turret turret)
    {
        turret.SetProjectileVisual(BarrelModuleDefinition.ProjectileVisual);
    }

    private void ClearProjectileVisual(Turret turret)
    {
        turret.ClearProjectileVisual();
    }

    private void SetTurretFireType(Turret turret)
    {
        turret.SetTurretFireType(BarrelModuleDefinition.FireType);
    }

    private void ClearTurretFireType(Turret turret)
    {
        turret.ClearTurretFireType();
    }

    private void HandleShotPerformed()
    {
        OnShotPerformed?.Invoke();
    }

    private void HandleShotsPerMinuteUpdated(float shotsPerMinute)
    {
        OnShotsPerMinuteUpdated?.Invoke(shotsPerMinute);
    }
}
