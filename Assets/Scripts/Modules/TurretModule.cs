using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class TurretModule : Holdable, IInteractable
{
    /// <summary>
    /// TurretModule work as an API to access different properties of a turret module
    /// ModuleDefinition: is the asset that defines all static data
    /// ModuleInstance: defines all runtimne variable data
    /// WorldModule: manages logic when the module is in the world && not in the inventory
    /// BuiltModule: manages logic when the module is already placed in a turret
    /// </summary>

    //private ModuleDefinition moduleDefinition;
    public ModuleDefinition ModuleDefinition => (ModuleDefinition)holdableDefinition;

    private WorldModule worldModule;

    private ModuleInstance moduleInstance;

    private BuiltModule builtModule;

    private ModuleState moduleState;

    public ModuleState ModuleState => moduleState;

    public bool CanInteract => moduleState == ModuleState.World;

    [Header("Built Module Parameters")]
    [SerializeField]
    private List<Anchorage> anchorages = new List<Anchorage>();

    [SerializeField]
    private ParticleSystem spawnParticles;

    [Header("World Module Parameters")]
    [SerializeField]
    private ItemPlacePreview itemPlacePreview;

    [Header("Muzzle Origins (Weapons Only)")]
    [SerializeField]
    private List<Transform> muzzleOrigins = new List<Transform>();

    protected override void Awake()
    {
        base.Awake();

        moduleInstance = new ModuleInstance(this);
        builtModule = new BuiltModule(this, anchorages, spawnParticles);
        worldModule = new WorldModule(this, itemPlacePreview);
    }

    public void SetState(ModuleState state, Turret turret = null)
    {
        moduleState = state;

        builtModule.SetMountedTurret(turret);
    }

    public int GetModuleWeight()
    {
        int weight = 0;

        StatContribution weightStat = ModuleDefinition.statsContributions.FirstOrDefault(x => x.statType == TurretStatType.Weight);

        if (weightStat != null)
            weight = weightStat.GetCurrentFlatValue(this);

        return weight;
    }

    public ModuleType GetModuleType()
    {
        return ModuleDefinition.ModuleType;
    }

    public float GetModuleWear()
    {
        return moduleInstance.CurrentWear;
    }

    public void SetModuleWear(float wear)
    {
        moduleInstance.SetWear(wear);
    }

    public void PlaySpawnParticles()
    {
        builtModule.PlaySpawnParticles();
    }

    public void SetParentModule(TurretModule parentModule)
    {
        builtModule.SetParentModule(parentModule);
    }

    public TurretModule GetPArentModule()
    {
        return builtModule.ParentModule;
    }

    public void AddChildModule(TurretModule turretModule)
    {
        builtModule.AddChildModule(turretModule);
    }

    public List<TurretModule> GetChildModules()
    {
        return builtModule.ChildModules;
    }

    public void RemoveChildModule(TurretModule turretModule)
    {
        builtModule.RemoveChildModule(turretModule);
    }

    public List<Anchorage> GetAnchorages()
    {
        return builtModule.Anchorages;
    }

    public float GetModuleRepairCost()
    {
        return moduleInstance.GetModuleRepairCost();
    }

    public void RepairModule()
    {
        moduleInstance.RepairModule();
    }

    public List<Transform> GetMuzzleOrigins()
    {
        return muzzleOrigins;
    }

    public void SetDefaultLayer()
    {
        SetMeshLayer(defaultLayer);
    }

    public void SetHoldableLayer()
    {
        SetMeshLayer(holdableLayer);
    }

    #region INTERACTION

    public void Interact(Player player)
    {
        if (moduleState != ModuleState.World)
            return;

        PickUpItem(player);
    }

    public override void UseItem(Player player)
    {
        worldModule.UseItem(player);
    }

    public override void EquipItem()
    {
        base.EquipItem();
        SetState(ModuleState.Equipped);
        worldModule.EquipItem();
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);
        SetState(ModuleState.World);
    }

    public override void UnequipItem()
    {
        worldModule.UnequipItem();
        SetState(ModuleState.Inventory);
        base.UnequipItem();
    }

    public override void BindEvents()
    {
        worldModule.BindEvents();
    }

    public override void UnbindEvents()
    {
        worldModule.UnbindEvents();
    }

    #endregion

    
}

public enum ModuleState 
{ 
    World, 
    Inventory, 
    Equipped, 
    Mounted 
}