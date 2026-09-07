using UnityEngine;

public class InventorySlot
{
    private int slotIndex;

    private Holdable slotItem;

    public InventorySlot(int index)
    {
        slotIndex = index;
    }

    public void SetSlotItem(Holdable item)
    {
        slotItem = item;
    }

    public Holdable GetSlotItem()
    {
        return slotItem;
    }

    public void DropItem()
    {
        slotItem = null;
    }

    public bool IsEmpty()
    {
        return slotItem == null;
    }

    public bool ContainsItem(Holdable item)
    {
        return item == slotItem;
    }

    public int GetSlotIndex()
    {
        return slotIndex;
    }
}
