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
        return ValidateModule(builtModule).Valid;
    }

    public ModuleValidationResult ValidateModule(BuiltModule builtModule)
    {
        ModuleValidationResult validationResult = new ModuleValidationResult
        {
            AvailableMountPoint = AcceptsModuleSlot(builtModule.GetModuleDefinition().slot),
            AcceptsWeight = AcceptsModuleWeight(builtModule.GetModuleWeight()),
            AcceptsPower = AcceptsModulePower(builtModule.GetModulePowerConsumption())
        };

        return validationResult;
    }

    public bool AcceptsModuleSlot(ModuleSlot moduleSlot)
    {
        return turretAnchorages.Where(x => x.fittingModule == moduleSlot && !x.Occupied).Any();
    }

    public bool AcceptsModuleWeight(int weight)
    {
        return turret.turretStats.GetStatOfType(TurretStatType.Weight).GetCurrentValue() + weight <= turret.turretStats.GetStatOfType(TurretStatType.MaxWeight).GetCurrentValue();
    }

    public bool AcceptsModulePower(int power)
    {
        return turret.turretStats.GetStatOfType(TurretStatType.PowerConsumption).GetCurrentValue() + power <= turret.turretStats.GetStatOfType(TurretStatType.PowerGeneration).GetCurrentValue();
    }

    public BuiltModule GetModule(ModuleSlot slot)
    {
        return builtModules.FirstOrDefault(m => m.GetModuleDefinition().slot == slot);
    }

    public Anchorage GetAnchorageForModuleSlot(ModuleSlot slot)
    {
        return turretAnchorages.Where(x => x.fittingModule == slot && !x.Occupied).FirstOrDefault();
    }

    public void PlaceModule(BuiltModule builtModule)
    {
        Anchorage anchorage = GetAnchorageForModuleSlot(builtModule.GetModuleType());

        if (anchorage == null)
            return;

        BuiltModule parentModule = GetParentModule(anchorage);

        builtModule.gameObject.SetActive(true);
        builtModule.transform.parent = anchorage.transform;
        builtModule.ResetTransform();
        builtModule.PlaySpawnParticles();

        builtModule.SetParentModule(parentModule);

        if (parentModule != null)
        {
            parentModule.AddChildModule(builtModule);
        }

        builtModules.Add(builtModule);

        turretAnchorages.AddRange(builtModule.GetAnchorages());

        anchorage.installedModule = builtModule;

        SoundDefinition assemblySfx = builtModule.GetModuleDefinition().assemblySfx;

        if (assemblySfx != null)
        {
            AudioManager.Instance.Play(assemblySfx, anchorage.transform.position);
        }
    }

    private BuiltModule GetParentModule(Anchorage anchorage)
    {
        if (anchorage.transform == turret.foundationAnchorage.transform)
            return null;

        return anchorage.GetComponentInParent<BuiltModule>();
    }

    public PreviewData GetPreviewData(BuiltModule module)
    {
        PreviewData previewData = new PreviewData
        {
            Anchorage = GetAnchorageForModuleSlot(module.GetModuleType()),
            ValidationResult = ValidateModule(module)
        };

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

    public void RemoveModule(BuiltModule module)
    {
        List<BuiltModule> modulesToRemove = new List<BuiltModule>();

        AddModuleAndChildren(module, modulesToRemove);

        modulesToRemove.Reverse();

        foreach (BuiltModule moduleToRemove in modulesToRemove)
        {
            RemoveSingleModule(moduleToRemove);
        }
    }

    private void AddModuleAndChildren(BuiltModule module, List<BuiltModule> result)
    {
        result.Add(module);

        foreach (BuiltModule child in module.GetChildModules())
        {
            AddModuleAndChildren(child, result);
        }
    }

    private void RemoveSingleModule(BuiltModule module)
    {
        BuiltModule parent = module.GetParentModule();

        if (parent != null)
        {
            parent.RemoveChildModule(module);
        }

        builtModules.Remove(module);

        foreach (Anchorage anchorage in module.GetAnchorages())
        {
            turretAnchorages.Remove(anchorage);
        }

        Anchorage parentAnchorage = module.transform.parent?.GetComponent<Anchorage>();

        if (parentAnchorage != null)
        {
            parentAnchorage.installedModule = null;
        }

        module.SetParentModule(null);

        turret.turretStats.RemoveModule(module);
        module.DetachFromTurret();
        module.transform.SetParent(null, true);
        module.Instance.SetState(ModuleState.World);
        module.gameObject.SetActive(true);

        if (PlayerInventory.Instance != null)
            PlayerInventory.Instance.TryStoreItem(module.GetComponent<WorldModule>());
    }

    public List<Anchorage> GetEmptyAnchorages()
    {
        return turretAnchorages.Where(x => !x.Occupied).ToList();
    }
}

public struct ModuleValidationResult
{
    public bool AvailableMountPoint;
    public bool AcceptsWeight;
    public bool AcceptsPower;

    public bool Valid => AvailableMountPoint && AcceptsWeight && AcceptsPower;
}
