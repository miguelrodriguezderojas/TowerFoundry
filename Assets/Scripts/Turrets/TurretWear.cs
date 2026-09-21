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
        List<BuiltModule> builtModules = turret.GetBuiltModules();

        foreach(BuiltModule module in builtModules)
        {
            float wear = module.GetModuleWear() - wearLossPerShot;

            module.SetModuleWear(wear);
        }

        turret.InvokeTurretUpdatedEvent();
    }

    public float GetCurrentTurretWear()
    {
        List<BuiltModule> builtModules = turret.GetBuiltModules();

        float totalWear = 0f;

        foreach (BuiltModule module in builtModules)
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
