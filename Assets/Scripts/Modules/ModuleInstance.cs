using UnityEngine;

public class ModuleInstance
{
    /// <summary>
    /// Manages runtime variable data of a turret module
    /// Should only be accesed from TurretModule
    /// </summary>

    private TurretModule turretModule;

    private float currentWear;
    public float CurrentWear => currentWear;

    public ModuleInstance(TurretModule turretModule)
    {
        this.turretModule = turretModule;
        SetWear(100f);
    }

    public void SetWear(float value)
    {
        currentWear = Mathf.Clamp(value, 0f, 100f);
    }

    public float GetModuleRepairCost()
    {
        float repairedWear = 100f - currentWear;

        float repairCost = repairedWear * turretModule.ModuleDefinition.wearRepairCostPerUnit;

        return repairCost;
    }

    public void RepairModule()
    {
        SetWear(100f);
    }
}
