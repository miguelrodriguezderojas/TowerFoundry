using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class TurretBuilder
{
    private Turret turret;

    private List<TurretModule> turretModules = new List<TurretModule>();

    private List<Anchorage> turretAnchorages = new List<Anchorage>();

    public TurretBuilder(Turret turret)
    {
        this.turret = turret;

        turretAnchorages.AddRange(turret.defaultAnchorages);
    }

    public bool AcceptsModule(TurretModule turretModule)
    {
        return ValidateModule(turretModule).Valid;
    }

    public ModuleValidationResult ValidateModule(TurretModule turretModule)
    {
        ModuleValidationResult validationResult = new ModuleValidationResult
        {
            AvailableMountPoint = AcceptsModuleSlot(turretModule.ModuleDefinition.ModuleType),
            AcceptsWeight = AcceptsModuleWeight(turretModule.GetModuleWeight()),
        };

        return validationResult;
    }

    public bool AcceptsModuleSlot(ModuleType moduleSlot)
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

    public TurretModule GetModule(ModuleType slot)
    {
        return turretModules.FirstOrDefault(m => m.ModuleDefinition.ModuleType == slot);
    }

    public Anchorage GetAnchorageForModuleSlot(ModuleType slot)
    {
        return turretAnchorages.Where(x => x.fittingModule == slot && !x.Occupied).FirstOrDefault();
    }

    public void PlaceModule(TurretModule turretModule)
    {
        Anchorage anchorage = GetAnchorageForModuleSlot(turretModule.GetModuleType());

        if (anchorage == null)
            return;

        TurretModule parentModule = GetParentModule(anchorage);

        turretModule.transform.SetParent(anchorage.transform, false);
        turretModule.ResetPosition();
        turretModule.ResetRotation();
        turretModule.RestoreOriginalWorldScale();
        turretModule.PlaySpawnParticles();

        turretModule.SetParentModule(parentModule);

        if (parentModule != null)
        {
            parentModule.AddChildModule(turretModule);
        }

        turretModules.Add(turretModule);

        turretModule.SetState(ModuleState.Mounted, turret);

        turretModule.InitializeTurret(turret);

        turretAnchorages.AddRange(turretModule.GetAnchorages());

        anchorage.installedModule = turretModule;

        SoundDefinition assemblySfx = turretModule.ModuleDefinition.assemblySfx;

        if (assemblySfx != null)
        {
            AudioManager.Instance.Play(assemblySfx, anchorage.transform.position);
        }
    }

    private TurretModule GetParentModule(Anchorage anchorage)
    {
        if(turret.defaultAnchorages.Contains(anchorage))
            return null;

        return anchorage.GetComponentInParent<TurretModule>();
    }

    public PreviewData GetPreviewData(TurretModule turretModule)
    {
        PreviewData previewData = new PreviewData
        {
            Anchorage = GetAnchorageForModuleSlot(turretModule.GetModuleType()),
            ValidationResult = ValidateModule(turretModule)
        };

        return previewData;
    }

    public bool HasAllRequiredModules()
    {
        bool hasModules = false;

        hasModules = turret.turretDefinition.requiredSlots.All(slot => GetModule(slot) != null);

        return turret.turretDefinition.requiredSlots.All(slot => GetModule(slot) != null);
    }

    public List<TurretModule> GetTurretModules()
    {
        return turretModules;
    }

    public TurretModule GetBuiltModuleOfSlot(ModuleType slot)
    {
        return turretModules.FirstOrDefault(x => x.ModuleDefinition.ModuleType == slot);
    }

    public int GetTotalRepairCost()
    {
        float repairCost = 0;

        foreach(TurretModule module in turretModules)
        {
            repairCost += module.GetModuleRepairCost();
        }

        return Mathf.RoundToInt(repairCost);
    }

    public void RepairBuiltModules()
    {
        foreach (TurretModule module in turretModules)
        {
            module.RepairModule();
        }
    }

    public void RemoveModule(TurretModule module)
    {
        List<TurretModule> modulesToRemove = new List<TurretModule>();

        AddModuleAndChildren(module, modulesToRemove);

        modulesToRemove.Reverse();

        foreach (TurretModule moduleToRemove in modulesToRemove)
        {
            RemoveSingleModule(moduleToRemove);
        }
    }

    private void AddModuleAndChildren(TurretModule module, List<TurretModule> result)
    {
        result.Add(module);

        foreach (TurretModule child in module.GetChildModules())
        {
            AddModuleAndChildren(child, result);
        }
    }

    private void RemoveSingleModule(TurretModule turretModule)
    {
        TurretModule parent = turretModule.GetPArentModule();

        if (parent != null)
        {
            parent.RemoveChildModule(turretModule);
        }

        turretModules.Remove(turretModule);

        turretModule.RemoveFromTurret(turret);

        foreach (Anchorage anchorage in turretModule.GetAnchorages())
        {
            turretAnchorages.Remove(anchorage);
        }

        Anchorage parentAnchorage = turretModule.transform.parent?.GetComponent<Anchorage>();

        if (parentAnchorage != null)
        {
            parentAnchorage.installedModule = null;
        }

        turretModule.SetParentModule(null);

        turret.turretStats.RemoveModule(turretModule);
        //turretModule.DetachFromTurret();
        turretModule.transform.SetParent(null, true);
        turretModule.SetState(ModuleState.World);
        turretModule.gameObject.SetActive(true);

        if (PlayerInventory.Instance != null)
            PlayerInventory.Instance.TryStoreItem(turretModule);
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
    public bool Valid => AvailableMountPoint && AcceptsWeight;
}
