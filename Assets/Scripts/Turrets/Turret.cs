using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Turret : MonoBehaviour
{
    [SerializeField]
    public List<Anchorage> defaultAnchorages;

    [SerializeField]
    public TurretDefinition turretDefinition;

    public TurretStats turretStats;

    public List<ProjectileEffect> projectileEffects = new List<ProjectileEffect>();

    public TurretModule PreviewModule { get; private set; }

    private TurretCombat turretCombat;

    private TurretBuilder turretBuilder;

    private TurretWear turretWear;

    public event Action OnTurretUpdated;
    public event Action OnUnlockStateChanged;

    public event Action OnModuleInstalled;
    public event Action OnModuleUninstalled;

    public event Action OnShotPerformed;

    public event Action<float> OnShotsPerMinuteUpdated;

    private TurretStatus turretStatus = TurretStatus.Blocked;

    [SerializeField]
    private bool StartsUnlocked = false;

    public int Floor => (int)turretDefinition.turretFloor;

    // Compatibility with the existing unlock manager's tier-named weighting API.
    public int Tier => Floor;

    public bool IsUnlocked => turretStatus != TurretStatus.Blocked;

    [SerializeField]
    private List<SpawnDirection> spawnDirections = new List<SpawnDirection>();

    public bool InCombat => turretCombat.InCombat;

    private void Awake()
    {
        turretCombat = new TurretCombat(this);
        turretBuilder = new TurretBuilder(this);
        turretStats = new TurretStats();
        turretWear = new TurretWear(this);

        turretCombat.OnShotPerformed += HandleShotPerformed;

        ApplyDefaultStats();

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
    
    private void ApplyDefaultStats()
    {
        foreach(StatContribution statContribution in turretDefinition.defaultStats)
        {
            turretStats.AddContribution(statContribution, null);
        }
    }

    #region MODULE PREVIEW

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

    #endregion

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

            ApplyModuleStats(turretModule);

            ClearPreviewModuleStats();

            turretBuilder.PlaceModule(turretModule);

            if (IsTurretCompleted())
            {
                turretStatus = TurretStatus.Active;
            }

            RecalculateShotsPerMinute();

            OnTurretUpdated?.Invoke();

            OnModuleInstalled?.Invoke();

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

        RecalculateShotsPerMinute();

        OnTurretUpdated?.Invoke();
    }

    public void RemoveModule(TurretModule turretModule)
    {
        if (turretModule == null || !GetTurretModules().Contains(turretModule)) 
            return;

        turretBuilder.RemoveModule(turretModule);

        ClearPreviewModuleStats();

        RecalculateShotsPerMinute();

        if (!IsTurretCompleted())
        {
            turretStatus = TurretStatus.Available;
        }

        OnTurretUpdated?.Invoke();

        OnModuleUninstalled?.Invoke();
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

    #region WEAPON INITIALIZE

    public void AddMuzzleOrigins(List<Transform> muzzleList)
    {
        turretCombat.AddMuzzleOrigins(muzzleList);
    }

    public void ClearMuzzleOrigins()
    {
        turretCombat.ClearMuzzleOrigins();
    }

    public void SetTurretRotators(List<TurretRotator> turretRotators)
    {
        turretCombat.SetTurretRotators(turretRotators);
    }

    public void ClearTurretRotators()
    {
        turretCombat.ClearTurretRotators();
    }

    public void SetProjectileVisual(ProjectileVisual projectileVisual)
    {
        turretCombat.SetProjectile(projectileVisual);
    }

    public void ClearProjectileVisual()
    {
        turretCombat.ClearProjectile();
    }

    public void SetAimFloor(bool aimFloor)
    {
        turretCombat.SetAimFloor(aimFloor);
    }

    public void SetAimOrigin(Transform aimOrigin)
    {
        turretCombat.SetAimOrigin(aimOrigin);
    }

    public void ClearAimOrigin()
    {
        turretCombat.ClearAimOrigin();
    }

    public void SetTurretFireType(TurretFireType turretFireType)
    {
        turretCombat.SetFireType(turretFireType);
    }

    public void ClearTurretFireType()
    {
        turretCombat.ClearFireType();
    }

    #endregion

    #region BATTERY INITIALIZE

    public void SetTurretFireMode(TurretFireMode turretFireMode)
    {
        turretCombat.SetFireMode(turretFireMode);
    }

    public void ClearTurretFireMode()
    {
        turretCombat.ClearFireMode();
    }

    #endregion

    private void RecalculateShotsPerMinute()
    {
        float shotsPerMinute = turretStats.GetStatOfType(TurretStatType.ShotsPerMinute).GetCurrentFloatValue();

        turretCombat.SetShotsPerMinute(shotsPerMinute);

        OnShotsPerMinuteUpdated?.Invoke(shotsPerMinute);
    }

    #region AMMO INITIALIZE

    public void AddProjectileEffect(ProjectileEffect projectileEffect)
    {
        if(!projectileEffects.Contains(projectileEffect))
            projectileEffects.Add(projectileEffect);
    }

    public void RemoveProjectileEffect(ProjectileEffect projectileEffect)
    {
        if (projectileEffects.Contains(projectileEffect))
            projectileEffects.Remove(projectileEffect);
    }

    #endregion

    private void HandleShotPerformed()
    {
        OnShotPerformed?.Invoke();
    }
}

public enum TurretStatus
{
    Blocked, 
    Available,
    Active
}
