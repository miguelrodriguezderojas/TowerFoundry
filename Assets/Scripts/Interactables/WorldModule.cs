using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private ModuleType moduleType;

    private TurretPlacement currentPointedTurretPlacement;

    [SerializeField]
    private float buildRange = 3f;

    [SerializeField]
    private LayerMask buildLayerMask;

    [SerializeField]
    private BuiltModule builtModule;

    protected override void Awake()
    {
        base.Awake();

        InstantiateBuiltModule();
    }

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

        TurretPlacement turretPlacement = null;

        if (Physics.Raycast(ray, out RaycastHit hit, buildRange, buildLayerMask))
        {
            turretPlacement = hit.collider.GetComponentInParent<TurretPlacement>();
        }

        if (turretPlacement == currentPointedTurretPlacement)
            return;

        currentPointedTurretPlacement = turretPlacement;
    }

    public override void UseItem(Player player)
    {
        if (currentPointedTurretPlacement == null)
            return;

        bool built = TryBuildComponent();

        if (built)
            Unequip(player);
    }

    private bool TryBuildComponent()
    {
        if (currentPointedTurretPlacement == null)
            return false;

        if (currentPointedTurretPlacement.AcceptsModuleOfType(moduleType))
        {
            currentPointedTurretPlacement.PlaceModule(builtModule);
            return true;
        }

        return false;
    }

    private void InstantiateBuiltModule()
    {
        builtModule = Instantiate(builtModule);
        builtModule.gameObject.SetActive(false);
        builtModule.SetWorldModule(this);
        builtModule.SetModuleType(moduleType);
    }

    private void Unequip(Player player)
    {
        player.HeldController.UnequipItem(false);
        gameObject.SetActive(false);
    }
}
