using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public bool CanInteract => true;

    private Turret currentPointedTurret;

    [SerializeField]
    private float buildRange = 3f;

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

    private void Update()
    {
        if (!isHeld)
            return;

        TryFindTurretPlacement();

        TryPlacePreview();
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);
        TryDisablePreview();
    }

    private void TryFindTurretPlacement()
    {
        Ray ray = new(Camera.main.transform.position, Camera.main.transform.forward);

        Turret turretPlacement = null;

        if (Physics.Raycast(ray, out RaycastHit hit, buildRange, buildLayerMask))
        {
            turretPlacement = hit.collider.GetComponentInParent<Turret>();
        }

        if (turretPlacement == currentPointedTurret)
            return;

        currentPointedTurret = turretPlacement;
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
    }

    private void TryPlacePreview()
    {
        if (currentPointedTurret == null)
        {
            TryDisablePreview();
            return;
        }

        Anchorage anchorage = currentPointedTurret.GetAnchorageForModuleType(definition.type);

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
