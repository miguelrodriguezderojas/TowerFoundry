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
    public TurretCombatCapabilities CombatCapabilities { get; } = new();
    public BuiltModule PreviewModule { get; private set; }

    private TurretCombat turretCombat;

    private TurretBuilder turretBuilder;

    private TurretWear turretWear;

    public event Action OnTurretUpdated;
    public event Action OnUnlockStateChanged;

    private TurretStatus turretStatus = TurretStatus.Blocked;

    [SerializeField]
    private bool StartsUnlocked = false;

    public int Floor => (int)turretDefinition.turretFloor;

    // Compatibility with the existing unlock manager's tier-named weighting API.
    public int Tier => Floor;

    public bool IsUnlocked => turretStatus != TurretStatus.Blocked;

    [SerializeField]
    private List<SpawnDirection> spawnDirections = new List<SpawnDirection>();

    private void Awake()
    {
        turretCombat = new TurretCombat(this);
        turretBuilder = new TurretBuilder(this);
        turretStats = new TurretStats();
        turretWear = new TurretWear(this);

        if (StartsUnlocked)
            turretStatus = TurretStatus.Available;
    }

    private void Start()
    {
        TurretManager.Instance.RegisterTurret(this);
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
        turretStats.ResetPreviews();
        PreviewModule = module;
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
        PreviewModule = null;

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

    private bool HasEnoughPower(bool preview = false)
    {
        var consumption = turretStats.GetStatOfType(TurretStatType.PowerConsumption);
        int powerConsumption = preview ? consumption.GetCurrentPreviewValue() : consumption.GetCurrentValue();

        var generation = turretStats.GetStatOfType(TurretStatType.PowerGeneration);
        int powerGeneration = preview ? generation.GetCurrentPreviewValue() : generation.GetCurrentValue();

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

    public TurretAttackCoverage GetAttackCoverage()
    {
        return new TurretAttackCoverage(transform,
            turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue(),
            turretStats.GetStatOfType(TurretStatType.RotationAngle).GetCurrentValue());
    }

    public bool TryBuildModule(WorldModule module)
    {
        if (module == null || module.Instance.State != ModuleState.Equipped) 
            return false;

        if (turretStatus == TurretStatus.Blocked)
            return false;

        if (turretBuilder.AcceptsModule(module.Built))
        {
            if (!PlayerInventory.Instance.RemoveForMount(module)) return false;
            BuiltModule builtModule = module.Built;
            module.Instance.SetState(ModuleState.Mounted, this);

            turretBuilder.PlaceModule(builtModule);

            ApplyModuleStats(builtModule);
            CombatCapabilities.Rebuild(GetBuiltModules());
            builtModule.InitializeTurret(this);
            ClearPreviewModuleStats();

            if (IsTurretCompleted())
            {
                turretStatus = TurretStatus.Active;
            }

            OnTurretUpdated?.Invoke();

            return true;
        }

        return false;
    }

    public PreviewData GetPreviewData(BuiltModule module)
    {
        return turretBuilder.GetPreviewData(module);
    }

    public ModuleValidationResult GetModulePreviewValidationResult()
    {
        if (PreviewModule == null) return ModuleValidationResult.Valid;
        var result = turretBuilder.ValidateModule(PreviewModule);
        if (result != ModuleValidationResult.Valid) return result;

        // Power affects operation, not mounting. Only the preview reports this warning.
        return HasEnoughPower(preview: true) ? ModuleValidationResult.Valid : ModuleValidationResult.NotEnoughAvailablePower;
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretCombat.SetTurretRotators(rotators);
    }

    public void SetWeaponModule(WeaponBuiltModule weaponBuiltModule)
    {
        turretCombat.SetWeaponBuiltModule(weaponBuiltModule);

        weaponBuiltModule.OnWeaponFire -= turretWear.ProcessWeaponShot;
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
        if (turretStatus == TurretStatus.Blocked)
            return;

        int repairCost = turretBuilder.GetTotalRepairCost();

        if (!PlayerEconomy.Instance.CanAfford(repairCost))
            return;

        PlayerEconomy.Instance.TrySpend(repairCost);

        turretBuilder.RepairBuiltModules();

        OnTurretUpdated?.Invoke();
    }

    public void RemoveModule(BuiltModule module)
    {
        if (module == null || !GetBuiltModules().Contains(module)) return;
        turretCombat.ResetModules();
        turretBuilder.RemoveModule(module);
        CombatCapabilities.Rebuild(GetBuiltModules());
        foreach (var remaining in GetBuiltModules()) remaining.InitializeTurret(this);
        ClearPreviewModuleStats();
        if (!IsTurretCompleted())
        {
            turretStatus = TurretStatus.Available;
        }
        OnTurretUpdated?.Invoke();
    }

    public void UnregisterWeapon(WeaponBuiltModule weapon)
    {
        weapon.OnWeaponFire -= turretWear.ProcessWeaponShot;
    }

    public int GetTotalRepairCost()
    {
        return turretBuilder.GetTotalRepairCost();
    }

    private void OnDestroy()
    {
        if (TurretManager.Instance != null) TurretManager.Instance.UnregisterTurret(this);
    }

    public float GetCurrentCondition() => turretWear.GetCurrentTurretWear();

    public TurretStatus GetTurretStatus()
    {
        return turretStatus;
    }

    public void SetTurretStatus(TurretStatus status)
    {
        if (turretStatus == status) return;
        bool wasUnlocked = IsUnlocked;
        turretStatus = status;
        OnTurretUpdated?.Invoke();
        if (wasUnlocked != IsUnlocked) OnUnlockStateChanged?.Invoke();
    }

    public List<SpawnDirection> GetSpawnDirections()
    {
        return spawnDirections;
    }

    public List<Anchorage> GetEmptyAnchorages()
    {
        return turretBuilder.GetEmptyAnchorages();
    }
}

public enum TurretStatus
{
    Blocked, 
    Available,
    Active
}
