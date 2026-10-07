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
    public TurretModule PreviewModule { get; private set; }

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

    private void ApplyModuleStats(TurretModule turretModule)
    {
        foreach(StatContribution statContribution in turretModule.ModuleDefinition.statsContributions)
        {
            turretStats.AddContribution(statContribution, turretModule);
        }
    }

    public void PreviewApplyModuleStats(TurretModule module)
    {
        turretStats.ResetPreviews();
        PreviewModule = module;
        ModuleDefinition definition = module.ModuleDefinition;

        List<StatContribution> stats = definition.statsContributions;

        foreach (StatContribution statContribution in definition.statsContributions)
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
        if (!turretBuilder.HasAllRequiredModules())
            return false;

        return true;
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

    public bool TryBuildModule(TurretModule turretModule)
    {
        if (turretModule == null || turretModule.ModuleState != ModuleState.Equipped) 
            return false;

        if (turretStatus == TurretStatus.Blocked)
            return false;

        if (turretBuilder.AcceptsModule(turretModule))
        {
            if (!PlayerInventory.Instance.RemoveForMount(turretModule)) 
                return false;

            turretModule.SetState(ModuleState.Mounted, this);

            turretBuilder.PlaceModule(turretModule);

            if(turretModule.ModuleDefinition is WeaponModuleDefinition)
            {
                WeaponModuleDefinition weaponModuleDefinition = turretModule.ModuleDefinition as WeaponModuleDefinition;

                turretCombat.SetProjectile(weaponModuleDefinition.ProjectileVisual);

                turretCombat.SetAimFloor(weaponModuleDefinition.AimFloor);
            }

            List<Transform> muzzleOrigins = turretModule.GetMuzzleOrigins();

            if(muzzleOrigins != null && muzzleOrigins.Count > 0)
            {
                turretCombat.AddMuzzleOrigins(muzzleOrigins);
            }

            ApplyModuleStats(turretModule);

            CombatCapabilities.Rebuild(GetTurretModules());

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

    public PreviewData GetPreviewData(TurretModule turretModule)
    {
        return turretBuilder.GetPreviewData(turretModule);
    }

    public ModuleValidationResult GetModulePreviewValidationResult()
    {
        return turretBuilder.ValidateModule(PreviewModule);
    }

    //public void SetTurretRotators(List<TurretRotator> rotators)
    //{
    //    turretCombat.SetTurretRotators(rotators);
    //}

    //public void SetWeaponModule(WeaponBuiltModule weaponBuiltModule)
    //{
    //    turretCombat.SetWeaponBuiltModule(weaponBuiltModule);

    //    weaponBuiltModule.OnWeaponFire -= turretWear.ProcessWeaponShot;
    //    weaponBuiltModule.OnWeaponFire += turretWear.ProcessWeaponShot;
    //}

    //public void SetFireBattery(FireBattery fireBattery)
    //{
    //    turretCombat.SetFireBattery(fireBattery);
    //}

    private void OnDrawGizmos()
    {
        if(turretCombat != null)
            turretCombat.OnDrawGizmos();
    }

    public List<TurretModule> GetTurretModules()
    {
        return turretBuilder.GetTurretModules();
    }

    public bool AcceptsModuleSlot(ModuleType moduleSlot)
    {
        return turretBuilder.AcceptsModuleSlot(moduleSlot);
    }

    public void InvokeTurretUpdatedEvent()
    {
        OnTurretUpdated?.Invoke();
    }

    public TurretModule GetBuiltModuleOfSlot(ModuleType slot)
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

    public void RemoveModule(TurretModule turretModule)
    {
        if (turretModule == null || !GetTurretModules().Contains(turretModule)) 
            return;

        turretCombat.ResetModules();

        turretBuilder.RemoveModule(turretModule);

        CombatCapabilities.Rebuild(GetTurretModules());

        //foreach (var remaining in GetTurretModules()) 
        //    remaining.InitializeTurret(this);

        ClearPreviewModuleStats();

        if (!IsTurretCompleted())
        {
            turretStatus = TurretStatus.Available;
        }

        OnTurretUpdated?.Invoke();
    }

    //public void UnregisterWeapon(WeaponBuiltModule weapon)
    //{
    //    weapon.OnWeaponFire -= turretWear.ProcessWeaponShot;
    //}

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
