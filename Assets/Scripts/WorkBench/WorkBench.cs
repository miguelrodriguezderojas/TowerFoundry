using UnityEngine;

public class WorkBench : MonoBehaviour, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private WorkBenchUI workBenchUI;

    private Player interactingPlayer;

    [SerializeField]
    private ScrewStorage storage;

    [SerializeField]
    private Transform spawnPoint;

    private void OnEnable()
    {
        workBenchUI.closeButton.onClick.AddListener(CloseUI);

        foreach (BuyModuleButton button in workBenchUI.buyModuleButtons)
        {
            button.OnClickBuyModule += TryBuyModule;
        }
    }

    private void OnDisable()
    {
        workBenchUI.closeButton.onClick.RemoveListener(CloseUI);

        foreach (BuyModuleButton button in workBenchUI.buyModuleButtons)
        {
            button.OnClickBuyModule -= TryBuyModule;
        }
    }

    public void Interact(Player player)
    {
        interactingPlayer = player;

        interactingPlayer.OpenUI();

        OpenUI();
    }

    private void OpenUI()
    {
        workBenchUI.OpenUI();
    }

    private void CloseUI()
    {
        interactingPlayer.CloseUI();

        interactingPlayer = null;

        workBenchUI.CloseUI();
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

        CloseUI();
    }
}
