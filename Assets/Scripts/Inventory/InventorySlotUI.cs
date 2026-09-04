using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField]
    private Image slotIcon;

    [SerializeField]
    private Image frame;

    public void SetItem(Holdable item)
    {
        slotIcon.sprite = item.GetItemSprite();
    }

    public void DropItem()
    {
        slotIcon.sprite = null;
    }

    public void SetFrameColor(Color frameColor)
    {
        frame.color = frameColor;
    }
}
