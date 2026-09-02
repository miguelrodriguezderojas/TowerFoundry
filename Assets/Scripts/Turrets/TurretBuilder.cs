using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class TurretBuilder
{
    private Turret turret;

    private List<BuiltModule> builtModules = new List<BuiltModule>();

    private List<Anchorage> turretAnchorages = new List<Anchorage>();

    public TurretBuilder(Turret turret)
    {
        this.turret = turret;

        turretAnchorages.Add(turret.foundationAnchorage);
    }

    public bool AcceptsModule(BuiltModule builtModule)
    {
        if (!AcceptsModuleSlot(builtModule.GetModuleDefinition().slot))
            return false;

        if (!AcceptsModuleWeight(builtModule.GetModuleWeight()))
            return false;

        return true;
    }

    public bool AcceptsModuleSlot(ModuleSlot moduleSlot)
    {
        return turretAnchorages.Where(x => x.fittingModule == moduleSlot && !x.occupied).Any();
    }

    public bool AcceptsModuleWeight(int weight)
    {
        return turret.turretStats.GetStatOfType(TurretStatType.Weight).GetCurrentValue() + weight <= turret.turretStats.GetStatOfType(TurretStatType.MaxWeight).GetCurrentValue();
    }

    public BuiltModule GetModule(ModuleSlot slot)
    {
        return builtModules.FirstOrDefault(m => m.GetModuleDefinition().slot == slot);
    }

    public Anchorage GetAnchorageForModuleSlot(ModuleSlot slot)
    {
        return turretAnchorages.Where(x => x.fittingModule == slot && !x.occupied).FirstOrDefault();
    }

    public void PlaceModule(BuiltModule builtModule)
    {
        Anchorage anchorage = GetAnchorageForModuleSlot(builtModule.GetModuleType());

        builtModule.gameObject.SetActive(true);
        builtModule.transform.parent = anchorage.transform;
        builtModule.ResetTransform();
        builtModule.PlaySpawnParticles();

        builtModules.Add(builtModule);

        turretAnchorages.AddRange(builtModule.GetAnchorages());

        anchorage.occupied = true;
    }

    public PreviewData GetPreviewData(ModuleDefinition moduleDefinition)
    {
        PreviewData previewData = new PreviewData
        {
            Anchorage = null,
            ValidWeight = false
        };

        previewData.Anchorage = GetAnchorageForModuleSlot(moduleDefinition.slot);

        previewData.ValidWeight = AcceptsModuleWeight(moduleDefinition.builtPrefab.GetModuleWeight());

        return previewData;
    }

    public bool HasAllRequiredModules()
    {
        return turret.turretDefinition.requiredSlots.All(slot => GetModule(slot) != null);
    }

    public List<BuiltModule> GetBuiltModules()
    {
        return builtModules;
    }

    public BuiltModule GetBuiltModuleOfSlot(ModuleSlot slot)
    {
        return builtModules.FirstOrDefault(x => x.GetModuleDefinition().slot == slot);
    }

    public int GetTotalRepairCost()
    {
        float repairCost = 0;

        foreach(BuiltModule module in builtModules)
        {
            repairCost += module.GetModuleRepairCost();
        }

        return Mathf.RoundToInt(repairCost);
    }

    public void RepairBuiltModules()
    {
        foreach (BuiltModule module in builtModules)
        {
            module.RepairModule();
        }
    }
}
