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

    public event Action OnTurretUpdated;

    [SerializeField]
    private TurretCombat turretCombat;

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
        return stats.CurrentWeight.GetCurrentValue() + weight <= stats.MaxWeight.GetCurrentValue();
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
        builtModule.PlaySpawnParticles();

        builtModules.Add(builtModule);

        turretAnchorages.AddRange(builtModule.GetAnchorages());

        ApplyModuleEffects(builtModule);
        ClearPreviewModuleEffects();

        anchorage.occupied = true;

        if(builtModule.GetModuleType() == ModuleSlot.Base)
        {
            BaseBuiltModule baseBuilt = builtModule as BaseBuiltModule;

            if(baseBuilt != null)
                turretCombat.SetTurretRotators(baseBuilt.rotators);
        }

        if(builtModule.GetModuleType() == ModuleSlot.Weapon)
        {
            WeaponBuiltModule weaponBuilt = builtModule as WeaponBuiltModule;

            if (weaponBuilt != null)
            {
                turretCombat.SetMuzzleOrigin(weaponBuilt.GetAimOrigin());
                turretCombat.SetWeaponBuiltModule(weaponBuilt);
            }   
        }

        if (builtModule.GetModuleType() == ModuleSlot.Battery)
        {
            FireBattery fireBattery = builtModule as FireBattery;

            if (fireBattery != null)
                turretCombat.SetFireBattery(fireBattery);
        }

        if (!turretCombat.combatActive)
            turretCombat.combatActive = IsTurretCompleted();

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
        stats.ResetPreviews();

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
        return stats.PowerConsumption.GetCurrentValue() <= stats.PowerGeneration.GetCurrentValue();
    }

    private bool HasAllRequiredModules()
    {
        return turretDefinition.requiredSlots.All(slot => GetModule(slot) != null);
    }

    public TurretDefinition GetTurretDefinition()
    {
        return turretDefinition;
    }

    public bool IsTowerActive()
    {
        return turretCombat.combatActive;
    }

    public void RotateTurretAngle(int angle)
    {
        transform.Rotate(0f, angle, 0f, Space.Self);
    }
}
