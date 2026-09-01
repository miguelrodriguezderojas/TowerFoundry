using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public bool CanInteract => true;

    private Turret currentPointedTurret;

    [SerializeField]
    private ModuleDefinition definition;

    [SerializeField]
    private ItemPlacePreview preview;

    private void Start()
    {
        AdjustPreviewMesh();
    }

    private void BindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
    }

    private void UnbindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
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
        BindEvents();
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);
        TryDisablePreview();
        UnbindEvents();
    }

    private void HandleCurrentTurret(Turret turret)
    {
        if (turret == null)
        {
            currentPointedTurret.ClearPreviewModuleStats();
            TryDisablePreview();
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
            Unequip(player);
    }

    private bool TryBuildComponent()
    {
        if (currentPointedTurret == null)
            return false;

        bool built = currentPointedTurret.TryBuildModule(definition);

        if (built)
        {
            TryDisablePreview();
            return true;
        }

        return false;
    }

    private void Unequip(Player player)
    {
        player.HeldController.UnequipItem(false);
        gameObject.SetActive(false);
        UnbindEvents();
    }

    private void TryPlacePreview()
    {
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
}
