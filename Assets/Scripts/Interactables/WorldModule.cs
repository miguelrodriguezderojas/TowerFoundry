using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public bool CanInteract => true;

    private Turret currentPointedTurret;

    [SerializeField]
    private ModuleDefinition definition;

    [SerializeField]
    private ItemPlacePreview preview;

    protected override void Awake()
    {
        base.Awake();
        AdjustPreviewMesh();
    }

    public override void BindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
        TryPlacePreview();
    }

    public override void UnbindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
        TryDisablePreview();
    }

    private void Update()
    {
        if (!isHeld)
            return;
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
    }

    private void HandleCurrentTurret(Turret turret)
    {
        if (turret == null)
        {
            if(currentPointedTurret != null)
            {
                currentPointedTurret.ClearPreviewModuleStats();
                TryDisablePreview();
            }    
        }

        currentPointedTurret = turret;

        if (currentPointedTurret != null)
        {
            if (turret.AcceptsModuleSlot(definition.slot))
            {
                currentPointedTurret.PreviewApplyModuleStats(definition.builtPrefab);
            } 
            TryPlacePreview();
        }
    }

    public override void UseItem(Player player)
    {
        if (currentPointedTurret == null)
            return;

        bool built = TryBuildComponent();

        if (built)
            UnequipItem();
    }

    private bool TryBuildComponent()
    {
        if (currentPointedTurret == null)
            return false;

        bool built = currentPointedTurret.TryBuildModule(definition);

        if (built)
        {
            TryDisablePreview();
            PlayerInventory.Instance.DropItem(this);
            return true;
        }

        return false;
    }

    private void TryPlacePreview()
    {
        if (currentPointedTurret == null)
            return;

        PreviewData previewData = currentPointedTurret.GetPreviewData(definition);

        if (previewData.Anchorage == null)
            return;

        if (previewData.ValidWeight)
        {
            preview.PlaceValidPreview(previewData.Anchorage.transform);
        }
        else
        {
            preview.PlaceWrongPreview(previewData.Anchorage.transform);
        }
    }

    private void TryDisablePreview()
    {
        if (preview.placed)
            preview.DisablePreview();
    }

    private void AdjustPreviewMesh()
    {
        Transform builtMeshPosition = definition.builtPrefab.GetMeshParentTransform();

        preview.SetMeshParentPosition(builtMeshPosition.localPosition);
    }

    public override Sprite GetItemSprite()
    {
        return definition.moduleIcon;
    }

    public override void EquipItem()
    {
        base.EquipItem();
        HandleCurrentTurret(TurretFinder.Instance.GetPointedTurret());
    }
}
