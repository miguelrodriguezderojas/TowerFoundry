using UnityEngine;

public class WorkBench : MonoBehaviour, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private WorkBenchUI workBenchUI;

    private void Start()
    {
        UpdateCurrentBalance();

        PlayerEconomy.Instance.OnAvailableBalanceChanged += UpdateCurrentBalance;
    }

    private void OnEnable()
    {
        workBenchUI.OnModuleCardClicked += HandleModuleCardClick;
    }

    private void OnDisable()
    {
        workBenchUI.OnModuleCardClicked -= HandleModuleCardClick;
    }

    public void Interact(Player player)
    {
        player.OpenUI(workBenchUI);
    }

    private void HandleModuleCardClick(TechTreeItemDefinition item)
    {
        // Research Console owns unlocks. Reject locked modules even if a UI event is invoked directly.
        if (item == null || TechTreeManager.Instance.GetItemState(item) != TechTreeItemState.Unlocked) return;
        TryBuyModule(item.Module);
    }

    private void TryBuyModule(ModuleDefinition module)
    {
        if (PlayerInventory.Instance.IsInventoryFull())
            return;

        if (!PlayerEconomy.Instance.CanAfford(module.price))
            return;

        BuyModule(module);
    }

    private void BuyModule(ModuleDefinition moduleDefinition)
    {
        PlayerEconomy.Instance.TrySpend(moduleDefinition.price);

        TurretModule turretModule = Instantiate(moduleDefinition.ModulePrefab, null);

        turretModule.PickUpItem(Player.Instance);
    }

    private void UpdateCurrentBalance(int _ = 0)
    {
        workBenchUI.SetCurrentBalanceUI(PlayerEconomy.Instance.AvailableBalance);
    }
}
