using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class BuiltModule : MonoBehaviour
{
    private BuiltModule parentModule;

    private List<BuiltModule> childModules = new List<BuiltModule>();

    [SerializeField]
    private List<Anchorage> anchorages = new List<Anchorage>();

    [SerializeField]
    private Transform meshParent;

    [SerializeField]
    private ParticleSystem spawnParticles;

    public ModuleInstance Instance => GetComponent<ModuleInstance>();

    public virtual void DetachFromTurret() { }

    public BuiltModule GetParentModule()
    {
        return parentModule;
    }

    public void SetParentModule(BuiltModule parentModule)
    {
        this.parentModule = parentModule;
    }

    public List<BuiltModule> GetChildModules()
    {
        return childModules;
    }

    public void AddChildModule(BuiltModule module)
    {
        childModules.Add(module);
    }

    public void RemoveChildModule(BuiltModule module)
    {
        childModules.Remove(module);
    }

    public ModuleSlot GetModuleType()
    {
        return GetModuleDefinition().slot;
    }

    public void ResetTransform()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    public abstract void InitializeTurret(Turret turret);

    public List<Anchorage> GetAnchorages()
    {
        return anchorages;
    }

    public Transform GetMeshParentTransform()
    {
        return meshParent;
    }

    public ModuleDefinition GetModuleDefinition()
    {
        return Instance.Definition;
    }

    public int GetModuleWeight()
    {
        int weight = 0;

        StatContribution weightStat = GetModuleDefinition().statsContributions.FirstOrDefault(x => x.statType == TurretStatType.Weight);

        if (weightStat != null)
            weight = weightStat.GetCurrentFlatValue(this);

        return weight;
    }

    public int GetModulePowerConsumption()
    {
        int powerConsumption = 0;

        StatContribution powerStat = GetModuleDefinition().statsContributions.FirstOrDefault(x => x.statType == TurretStatType.PowerConsumption);

        if (powerStat != null)
            powerConsumption = powerStat.GetCurrentFlatValue(this);

        return powerConsumption;
    }

    public void PlaySpawnParticles()
    {
        if (spawnParticles != null) spawnParticles.Play();
    }

    public float GetModuleWear()
    {
        return Instance.CurrentWear;
    }

    public void SetModuleWear(float wear)
    {
        Instance.SetWear(wear);
    }

    public float GetModuleRepairCost()
    {
        float repairedWear = 100f - GetModuleWear();

        float repairCost = repairedWear * GetModuleDefinition().wearRepairCostPerUnit;

        return repairCost;
    }

    public void RepairModule()
    {
        Instance.SetWear(100f);
    }
}
