using System.Collections.Generic;
using UnityEngine;

public class TurretWear
{
    Turret turret;

    private float wearLossPerShot = 0.01f;

    public TurretWear(Turret turret)
    {
        this.turret = turret;
    }

    public void ProcessWeaponShot()
    {
        List<TurretModule> turretModules = turret.GetTurretModules();

        foreach(TurretModule module in turretModules)
        {
            float wear = module.GetModuleWear() - wearLossPerShot;

            module.SetModuleWear(wear);
        }

        turret.InvokeTurretUpdatedEvent();
    }

    public float GetCurrentTurretWear()
    {
        List<TurretModule> builtModules = turret.GetTurretModules();

        float totalWear = 0f;

        foreach (TurretModule module in builtModules)
        {
            totalWear += module.GetModuleWear();
        }

        return builtModules.Count == 0 ? 0f : totalWear / builtModules.Count;
    }

    public int GetFormattedCurrentWear()
    {
        return Mathf.RoundToInt(GetCurrentTurretWear());
    }
}
