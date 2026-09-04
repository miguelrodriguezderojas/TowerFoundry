using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField]
    private Image slotIcon;

    public void SetItem(Holdable item)
    {
        slotIcon.sprite = item.GetItemSprite();
    }

    public void DropItem()
    {
        slotIcon.sprite = null;
    }
}
