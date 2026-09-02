using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField]
    public Anchorage foundationAnchorage;

    [SerializeField]
    public TurretDefinition turretDefinition;

    public TurretStats turretStats;

    private TurretCombat turretCombat;

    private TurretBuilder turretBuilder;

    private TurretWear turretWear;

    private ScrewStorage turretStorage;

    public event Action OnTurretUpdated;

    private void Awake()
    {
        turretCombat = new TurretCombat(this);
        turretBuilder = new TurretBuilder(this);
        turretStats = new TurretStats();
        turretWear = new TurretWear(this);

        turretStorage = GetComponent<ScrewStorage>();
    }

    private void Update()
    {
        turretCombat.Tick();
    }

    private void ApplyModuleStats(BuiltModule module)
    {
        foreach(StatContribution statContribution in module.GetModuleDefinition().statsContributions)
        {
            turretStats.AddContribution(statContribution, module);
        }
    }

    public void PreviewApplyModuleStats(BuiltModule module)
    {
        ModuleDefinition definition = module.GetModuleDefinition();

        List<StatContribution> stats = module.GetModuleDefinition().statsContributions;

        foreach (StatContribution statContribution in module.GetModuleDefinition().statsContributions)
        {
            turretStats.AddPreviewContribution(statContribution, module);
        }

        OnTurretUpdated?.Invoke();
    }

    public void ClearPreviewModuleStats()
    {
        turretStats.ResetPreviews();

        OnTurretUpdated?.Invoke();
    }

    private bool IsTurretCompleted()
    {
        if (!HasEnoughPower())
            return false;

        if (!turretBuilder.HasAllRequiredModules())
            return false;

        return true;
    }

    private bool HasEnoughPower()
    {
        int powerConsumption = turretStats.GetStatOfType(TurretStatType.PowerConsumption).GetCurrentValue();

        int powerGeneration = turretStats.GetStatOfType(TurretStatType.PowerGeneration).GetCurrentValue();

        return powerConsumption <= powerGeneration;
    }

    public bool IsTowerActive()
    {
        return turretCombat.combatActive;
    }

    public void RotateTurretAngle(int angle)
    {
        transform.Rotate(0f, angle, 0f, Space.Self);
    }

    public bool TryBuildModule(ModuleDefinition module)
    {
        if (turretBuilder.AcceptsModule(module.builtPrefab))
        {
            BuiltModule builtModule = Instantiate(module.builtPrefab);

            turretBuilder.PlaceModule(builtModule);

            builtModule.InitializeTurret(this);

            ApplyModuleStats(builtModule);
            ClearPreviewModuleStats();

            if (!turretCombat.combatActive)
                turretCombat.combatActive = IsTurretCompleted();

            OnTurretUpdated?.Invoke();

            return true;
        }

        return false;
    }

    public PreviewData GetPreviewData(ModuleDefinition moduleDefinition)
    {
        return turretBuilder.GetPreviewData(moduleDefinition);
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretCombat.SetTurretRotators(rotators);
    }

    public void SetWeaponModule(WeaponBuiltModule weaponBuiltModule)
    {
        turretCombat.SetWeaponBuiltModule(weaponBuiltModule);

        weaponBuiltModule.OnWeaponFire += turretWear.ProcessWeaponShot;
    }

    public void SetFireBattery(FireBattery fireBattery)
    {
        turretCombat.SetFireBattery(fireBattery);
    }

    private void OnDrawGizmos()
    {
        if(turretCombat != null)
            turretCombat.OnDrawGizmos();
    }

    public List<BuiltModule> GetBuiltModules()
    {
        return turretBuilder.GetBuiltModules();
    }

    public bool AcceptsModuleSlot(ModuleSlot moduleSlot)
    {
        return turretBuilder.AcceptsModuleSlot(moduleSlot);
    }

    public void InvokeTurretUpdatedEvent()
    {
        OnTurretUpdated?.Invoke();
    }

    public BuiltModule GetBuiltModuleOfSlot(ModuleSlot slot)
    {
        return turretBuilder.GetBuiltModuleOfSlot(slot);
    }

    public void TryRepairTurret()
    {
        int repairCost = turretBuilder.GetTotalRepairCost();

        if (!turretStorage.CanAfford(repairCost))
            return;

        turretStorage.Remove(repairCost);

        turretBuilder.RepairBuiltModules();

        OnTurretUpdated?.Invoke();
    }

    public int GetTotalRepairCost()
    {
        return turretBuilder.GetTotalRepairCost();
    }
}
