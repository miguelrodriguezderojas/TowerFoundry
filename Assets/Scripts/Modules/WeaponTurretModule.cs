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

    private void InitializeMuzzleOrigins(Turret turret)
    {
        if (muzzleOrigins == null || muzzleOrigins.Count <= 0)
            return;

        turret.AddMuzzleOrigins(muzzleOrigins);
    }

    private void SetProjectileVisual(Turret turret)
    {
        turret.SetProjectileVisual(WeaponModuleDefinition.ProjectileVisual);
    }

    private void SetAimFloor(Turret turret)
    {
        turret.SetAimFloor(WeaponModuleDefinition.AimFloor);
    }

    private void SetAimOrigin(Turret turret)
    {
        turret.SetAimOrigin(aimOrigin);
    }

    private void SetTurretFireType(Turret turret)
    {
        turret.SetTurretFireType(WeaponModuleDefinition.FireType);
    }
}
