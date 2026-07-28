using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public bool CanInteract => true;

    private Turret currentPointedTurret;

    [SerializeField]
    private LayerMask buildLayerMask;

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

        TryPlacePreview();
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
            currentPointedTurret.ClearPreviewModuleEffects();

        currentPointedTurret = turret;

        if (currentPointedTurret != null)
            currentPointedTurret.PreviewApplyModuleEffects(definition.builtPrefab);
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

        if (currentPointedTurret.AcceptsModule(definition.builtPrefab))
        {
            currentPointedTurret.PlaceModule(definition.builtPrefab);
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
        if (currentPointedTurret == null)
        {
            TryDisablePreview();
            return;
        }

        Anchorage anchorage = currentPointedTurret.GetAnchorageForModuleSlot(definition.slot);

        if (anchorage == null)
            return;

        if (currentPointedTurret.AcceptsModuleWeight(definition.builtPrefab.GetModuleWeight()))
        {
            preview.PlaceValidPreview(anchorage.transform);
        }
        else
        {
            preview.PlaceWrongPreview(anchorage.transform);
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
