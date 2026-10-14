using System.Collections.Generic;
using UnityEngine;

public class WeaponTurretModule : TurretModule
{
    public WeaponModuleDefinition WeaponModuleDefinition => (WeaponModuleDefinition)ModuleDefinition;

    public override void InitializeTurret(Turret turret)
    {
        SetAimFloor(turret);
    }
    
    private void SetAimFloor(Turret turret)
    {
        turret.SetAimFloor(WeaponModuleDefinition.AimFloor);
    }

    
}
