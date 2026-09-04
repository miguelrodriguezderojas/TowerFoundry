using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class InventoryUI : MonoBehaviour, IWorldInitializable
{
    [SerializeField]
    private List<InventorySlotUI> inventorySlotsUI = new List<InventorySlotUI>();

    private void Initialize()
    {
        PlayerInventory.Instance.OnPickedUpItem += PickUpItem;
        PlayerInventory.Instance.OnDroppedItem += DropItem;
    }

    private void PickUpItem(Holdable item, int index)
    {
        inventorySlotsUI[index].SetItem(item);
    }

    private void DropItem(int index)
    {
        inventorySlotsUI[index].DropItem();
    }

    public Task InitializeWorld()
    {
        Initialize();

        return Task.CompletedTask;
    }
}
