using UnityEngine;

public class WorkBench : MonoBehaviour, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private WorkBenchUI workBenchUI;

    [SerializeField]
    private ScrewStorage storage;

    [SerializeField]
    private Transform spawnPoint;

    private void Start()
    {
        UpdateCurrentBalance();
    }

    private void OnEnable()
    {
        foreach (ModuleCard moduleCard in workBenchUI.moduleCards)
        {
            moduleCard.OnClickModuleCard += HandleModuleCardClick;
        }

        storage.OnAmountChanged += UpdateCurrentBalance;
    }

    private void OnDisable()
    {
        foreach (ModuleCard moduleCard in workBenchUI.moduleCards)
        {
            moduleCard.OnClickModuleCard -= HandleModuleCardClick;
        }

        storage.OnAmountChanged -= UpdateCurrentBalance;
    }

    public void Interact(Player player)
    {
        player.OpenUI(workBenchUI);
    }

    private void HandleModuleCardClick(TechTreeItemDefinition item)
    {
        TechTreeItemState state = TechTreeManager.Instance.GetItemState(item);

        switch (state)
        {
            case TechTreeItemState.Unlocked:
                TryBuyModule(item.Module);
                break;

            case TechTreeItemState.Available:
                TryUnlockModule(item);
                break;

        }
    }

    private void TryBuyModule(ModuleDefinition module)
    {
        if (storage.CanAfford(module.price))
        {
            BuyModule(module);
        }
        else
        {
            Debug.Log($"Not enough money for {module.moduleName}");
        }
    }

    private void BuyModule(ModuleDefinition module)
    {
        storage.Remove(module.price);

        WorldModule worldModule = Instantiate(module.modulePrefab, null);
        worldModule.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        Player.Instance.CloseUI();
    }

    private void TryUnlockModule(TechTreeItemDefinition item)
    {
        if (storage.CanAfford(item.UnlockCost))
        {
            UnlockModule(item);
        }
    }

    private void UnlockModule(TechTreeItemDefinition item)
    {
        storage.Remove(item.UnlockCost);

        TechTreeManager.Instance.UnlockItem(item);
    }

    private void UpdateCurrentBalance()
    {
        workBenchUI.SetCurrentBalanceUI(storage.CurrentAmount);
    }
}
