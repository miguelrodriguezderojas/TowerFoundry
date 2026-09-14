using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public ModuleInstance Instance => GetComponent<ModuleInstance>();
    public BuiltModule Built => GetComponent<BuiltModule>();
    public bool CanInteract => Instance.State == ModuleState.World;

    private Turret currentPointedTurret;

    private ModuleDefinition definition => Instance.Definition;
    private bool eventsBound;

    [SerializeField]
    private ItemPlacePreview preview;

    protected override void Awake()
    {
        base.Awake();
        AdjustPreviewMesh();
    }

    public override void BindEvents()
    {
        if (eventsBound) return;
        // Recover a preview hidden by an external deactivation, now that activation has finished.
        preview.DisablePreview();
        eventsBound = true;
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
        TryPlacePreview();
    }

    public override void UnbindEvents()
    {
        UnsubscribeEvents();
        TryDisablePreview();
    }

    private void UnsubscribeEvents()
    {
        if (!eventsBound) return;
        eventsBound = false;
        if (currentPointedTurret != null) currentPointedTurret.ClearPreviewModuleStats();
        currentPointedTurret = null;
        if (TurretFinder.Instance != null)
            TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
    }

    public void Interact(Player player)
    {
        if (!CanInteract)
            return;

        PickUpItem(player);
    }

    private void HandleCurrentTurret(Turret turret)
    {
        if (currentPointedTurret != null) currentPointedTurret.ClearPreviewModuleStats();
        TryDisablePreview();
        currentPointedTurret = turret;

        if (currentPointedTurret != null)
        {
            if (turret.AcceptsModuleSlot(definition.slot))
            {
                currentPointedTurret.PreviewApplyModuleStats(Built);
            }
            TryPlacePreview();
        }
    }

    public override void UseItem(Player player)
    {
        if (currentPointedTurret == null)
            return;

        TryBuildComponent();
    }

    private bool TryBuildComponent()
    {
        if (currentPointedTurret == null)
            return false;

        bool built = currentPointedTurret.TryBuildModule(this);

        if (built)
        {
            TryDisablePreview();
            return true;
        }

        return false;
    }

    private void TryPlacePreview()
    {
        if (currentPointedTurret == null)
            return;

        TurretStatus turretStatus = currentPointedTurret.GetTurretStatus();

        PreviewData previewData = currentPointedTurret.GetPreviewData(Built);

        if (previewData.Anchorage == null)
            return;

        if (!previewData.ValidWeight || turretStatus == TurretStatus.Blocked)
        {
            preview.PlaceWrongPreview(previewData.Anchorage.transform);
        }
        else
        {
            preview.PlaceValidPreview(previewData.Anchorage.transform);
        }
    }

    private void TryDisablePreview()
    {
        if (preview != null && preview.placed)
            preview.DisablePreview();
    }

    private void AdjustPreviewMesh()
    {
        Transform builtMeshPosition = Built.GetMeshParentTransform();

        preview.SetMeshParentPosition(builtMeshPosition.localPosition);
    }

    public override Sprite GetItemSprite()
    {
        return definition.moduleIcon;
    }

    public override void UnequipItem()
    {
        // Return the preview before changing visibility or deactivating the owner.
        UnbindEvents();
        Instance.SetState(ModuleState.Inventory);
        base.UnequipItem();
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        Instance.SetState(ModuleState.World);
        base.DropItem(player, dropOrigin);
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
        if (preview != null) preview.HidePreview();
    }

    private void OnDestroy()
    {
        // A preview detached when the owner was disabled must not outlive its module.
        if (preview != null && !preview.transform.IsChildOf(transform))
            Destroy(preview.gameObject);
    }

    public override void EquipItem()
    {
        Instance.SetState(ModuleState.Equipped);
        base.EquipItem();
        HandleCurrentTurret(TurretFinder.Instance.GetPointedTurret());
    }
}
