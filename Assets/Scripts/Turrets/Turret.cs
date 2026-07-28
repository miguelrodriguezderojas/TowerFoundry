using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField]
    private Anchorage foundationAnchorage;

    [SerializeField]
    private TurretDefinition turretDefinition;

    private List<BuiltModule> builtModules = new List<BuiltModule>();

    private List<Anchorage> turretAnchorages = new List<Anchorage>();

    public TurretStats stats = new TurretStats();

    public TurretStats previewStats = new TurretStats();

    private bool active = false;

    public event Action OnTurretUpdated;

    private void Awake()
    {
        turretAnchorages.Add(foundationAnchorage);
    }

    public bool AcceptsModule(BuiltModule builtModule)
    {
        if (!AcceptsModuleSlot(builtModule.GetModuleDefinition().slot))
            return false;

        if (!AcceptsModuleWeight(builtModule.GetModuleWeight()))
            return false;

        return true;
    }

    private bool AcceptsModuleSlot(ModuleSlot moduleSlot)
    {
        return turretAnchorages.Where(x => x.fittingModule == moduleSlot && !x.occupied).Any();
    }

    public bool AcceptsModuleWeight(int weight)
    {
        return stats.CurrentWeight + weight <= stats.MaxWeight;
    }

    public void PlaceModule(BuiltModule builtModule)
    {
        Anchorage anchorage = GetAnchorageForModuleSlot(builtModule.GetModuleType());
        
        if (anchorage == null)
            return;

        builtModule = Instantiate(builtModule);
        builtModule.gameObject.SetActive(true);
        builtModule.transform.parent = anchorage.transform;
        builtModule.ResetTransform();

        builtModules.Add(builtModule);

        turretAnchorages.AddRange(builtModule.GetAnchorages());

        ApplyModuleEffects(builtModule);
        ClearPreviewModuleEffects();

        if (!active)
            active = IsTurretCompleted();

        anchorage.occupied = true;

        OnTurretUpdated?.Invoke();
    }

    public Anchorage GetAnchorageForModuleSlot(ModuleSlot slot)
    {
        return turretAnchorages.Where(x => x.fittingModule == slot && !x.occupied).FirstOrDefault();
    }

    private void ApplyModuleEffects(BuiltModule builtModule)
    {
        foreach (ModuleEffect effect in builtModule.GetModuleDefinition().effects)
        {
            effect.Apply(this);
        }
    }

    public void PreviewApplyModuleEffects(BuiltModule builtModule)
    {
        foreach (ModuleEffect effect in builtModule.GetModuleDefinition().effects)
        {
            effect.PreviewApply(this);
        }
        OnTurretUpdated?.Invoke();
    }

    public void ClearPreviewModuleEffects()
    {
        previewStats.ResetStats();

        OnTurretUpdated?.Invoke();
    }

    public BuiltModule GetModule(ModuleSlot slot)
    {
        return builtModules.FirstOrDefault(m => m.GetModuleDefinition().slot == slot);
    }

    private bool IsTurretCompleted()
    {
        if (!HasEnoughPower())
            return false;

        if (!HasAllRequiredModules())
            return false;

        return true;
    }

    private bool HasEnoughPower()
    {
        return stats.PowerConsumption <= stats.PowerGeneration;
    }

    private bool HasAllRequiredModules()
    {
        return turretDefinition.requiredSlots.All(slot => GetModule(slot) != null);
    }

    public TurretDefinition GetTurretDefinition()
    {
        return turretDefinition;
    }
}
