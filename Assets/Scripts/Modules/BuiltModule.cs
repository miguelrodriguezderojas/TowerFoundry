using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class BuiltModule : MonoBehaviour
{
    [SerializeField]
    private List<Anchorage> anchorages = new List<Anchorage>();

    [SerializeField]
    private ModuleDefinition definition;

    [SerializeField]
    private Transform meshParent;

    [SerializeField]
    private ParticleSystem spawnParticles;

    private float moduleWear = 100f;

    private void Awake()
    {
        moduleWear = 100f;
    }

    public ModuleSlot GetModuleType()
    {
        return definition.slot;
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
        return definition;
    }

    public int GetModuleWeight()
    {
        int weight = 0;

        StatContribution weightStat = definition.statsContributions.FirstOrDefault(x => x.statType == TurretStatType.Weight);

        if (weightStat != null)
            weightStat.GetCurrentFlatValue();

        return weight;
    }

    public int GetModulePowerConsumption()
    {
        int powerConsumption = 0;

        StatContribution powerStat = definition.statsContributions.FirstOrDefault(x => x.statType == TurretStatType.PowerConsumption);

        if (powerStat != null)
            powerStat.GetCurrentFlatValue();

        return powerConsumption;
    }

    public void PlaySpawnParticles()
    {
        spawnParticles.Play();
    }

    public float GetModuleWear()
    {
        return moduleWear;
    }

    public void SetModuleWear(float wear)
    {
        moduleWear = wear;
    }

    public float GetModuleRepairCost()
    {
        float repairedWear = 100f - moduleWear;

        float repairCost = repairedWear * definition.wearRepairCostPerUnit;

        return repairCost;
    }

    public void RepairModule()
    {
        moduleWear = 100f;
    }
}
