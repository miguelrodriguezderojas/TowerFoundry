using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour, IWorldInitializable
{
    [SerializeField]
    private List<InventorySlotUI> inventorySlotsUI = new List<InventorySlotUI>();

    [SerializeField]
    private Color defaultColor;

    [SerializeField]
    private Color selectedColor;

    [SerializeField]
    private ItemDetailsUI itemDetailsUI;

    private void Initialize()
    {
        PlayerInventory.Instance.OnPickedUpItem += PickUpItem;
        PlayerInventory.Instance.OnDroppedItem += DropItem;
        PlayerInventory.Instance.OnSlotSelected += SelectSlot;
    }

    private void PickUpItem(Holdable item, int index)
    {
        inventorySlotsUI[index].SetItem(item);
    }

    private void DropItem(int index)
    {
        inventorySlotsUI[index].DropItem();
    }

    private void SelectSlot(int index)
    {
        DisableAllSlots();
        SetEquippedItem();

        inventorySlotsUI[index].SetFrameColor(selectedColor);
    }

    public Task InitializeWorld()
    {
        Initialize();

        return Task.CompletedTask;
    }

    private void DisableAllSlots()
    {
        foreach(InventorySlotUI slotUI in inventorySlotsUI)
        {
            slotUI.SetFrameColor(defaultColor);
        }
    }

    private void SetEquippedItem()
    {
        itemDetailsUI.LoadItemDetails(PlayerInventory.Instance.GetSelectedItem());
    }
}
