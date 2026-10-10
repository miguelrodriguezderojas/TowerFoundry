using UnityEngine;

public class AmmoTurretModule : TurretModule
{
    public AmmoModuleDefinition AmmoModuleDefinition => (AmmoModuleDefinition)ModuleDefinition;

    public override void InitializeTurret(Turret turret)
    {
        AddProjectileEffect(turret);
    }

    private void AddProjectileEffect(Turret turret)
    {
        turret.AddProjectileEffect(AmmoModuleDefinition.ProjectileEffect);
    }

    public override void RemoveFromTurret(Turret turret)
    {
        RemoveProjectileEffect(turret);
    }

    private void RemoveProjectileEffect(Turret turret)
    {
        turret.RemoveProjectileEffect(AmmoModuleDefinition.ProjectileEffect);
    }
}
