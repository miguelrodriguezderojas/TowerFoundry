using UnityEngine;

public class BatteryTurretModule : TurretModule
{
    public BatteryModuleDefinition batteryModuleDefinition => (BatteryModuleDefinition)ModuleDefinition;

    public override void InitializeTurret(Turret turret)
    {
        base.InitializeTurret(turret);
    }

    public override void RemoveFromTurret(Turret turret)
    {
        ClearTurretFireMode(turret);
    }

    private void SetTurretFireMode(Turret turret)
    {
        turret.SetTurretFireMode(batteryModuleDefinition.FireMode);
    }

    private void ClearTurretFireMode(Turret turret)
    {
        turret.ClearTurretFireMode();
    }
}
