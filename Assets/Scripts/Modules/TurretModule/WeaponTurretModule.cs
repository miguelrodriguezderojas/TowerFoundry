using System.Collections.Generic;
using UnityEngine;

public class WeaponTurretModule : TurretModule
{
    [Header("Muzzle Origins")]
    [SerializeField]
    private List<Transform> muzzleOrigins = new List<Transform>();

    [Header("Aim Origin")]
    [SerializeField]
    private Transform aimOrigin;

    public WeaponModuleDefinition WeaponModuleDefinition => (WeaponModuleDefinition)ModuleDefinition;

    public override void InitializeTurret(Turret turret)
    {
        InitializeMuzzleOrigins(turret);
        SetProjectileVisual(turret);
        SetAimFloor(turret);
        SetAimOrigin(turret);
        SetTurretFireType(turret);
    }

    public override void RemoveFromTurret(Turret turret)
    {
        RemoveMuzzleOrigins(turret);
        ClearProjectileVisual(turret);
        ClearAimOrigin(turret);
        ClearTurretFireType(turret);
    }

    private void InitializeMuzzleOrigins(Turret turret)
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

    private void SetProjectileVisual(Turret turret)
    {
        turret.SetProjectileVisual(WeaponModuleDefinition.ProjectileVisual);
    }

    private void ClearProjectileVisual(Turret turret)
    {
        turret.ClearProjectileVisual();
    }

    private void SetAimFloor(Turret turret)
    {
        turret.SetAimFloor(WeaponModuleDefinition.AimFloor);
    }

    private void SetAimOrigin(Turret turret)
    {
        turret.SetAimOrigin(aimOrigin);
    }

    private void ClearAimOrigin(Turret turret)
    {
        turret.ClearAimOrigin();
    }

    private void SetTurretFireType(Turret turret)
    {
        turret.SetTurretFireType(WeaponModuleDefinition.FireType);
    }

    private void ClearTurretFireType(Turret turret)
    {
        turret.ClearTurretFireType();
    }
}
