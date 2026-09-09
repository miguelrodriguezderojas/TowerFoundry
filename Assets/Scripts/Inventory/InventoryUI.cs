using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class InventoryUI : CoordinatedUI, IWorldInitializable
{
    protected override GameObject UIRoot => gameObject;
    protected override bool IsHUD => true;

    [SerializeField]
    private List<InventorySlotUI> inventorySlotsUI = new List<InventorySlotUI>();

    [SerializeField]
    private Color defaultColor;

    [SerializeField]
    private Color selectedColor;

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
}
