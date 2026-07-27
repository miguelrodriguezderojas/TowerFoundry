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

    private void Update()
    {
        if (!isHeld)
            return;

        TryFindTurretPlacement();
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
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

        if (currentPointedTurret.AcceptsModuleOfType(definition.type))
        {
            currentPointedTurret.PlaceModule(definition.builtPrefab);
            return true;
        }

        return false;
    }

    private void Unequip(Player player)
    {
        player.HeldController.UnequipItem(false);
        gameObject.SetActive(false);
    }
}
