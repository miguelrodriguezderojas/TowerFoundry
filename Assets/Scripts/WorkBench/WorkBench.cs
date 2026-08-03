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

    private void OnEnable()
    {
        foreach (BuyModuleButton button in workBenchUI.buyModuleButtons)
        {
            button.OnClickBuyModule += TryBuyModule;
        }
    }

    private void OnDisable()
    {
        foreach (BuyModuleButton button in workBenchUI.buyModuleButtons)
        {
            button.OnClickBuyModule -= TryBuyModule;
        }
    }

    public void Interact(Player player)
    {
        player.OpenUI(workBenchUI);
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

        WorldModule worldModule = Instantiate(module.worldPrefab, null);
        worldModule.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

        Player.Instance.CloseUI();
    }
}
