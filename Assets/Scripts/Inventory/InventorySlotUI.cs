using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField]
    private Image slotIcon;

    [SerializeField]
    private Image frame;

    [SerializeField] private Image background;
    [SerializeField] private Image emptyMarker;
    [SerializeField] private Image[] selectionAccents;

    private void OnEnable() => RefreshOccupancy();

    public void SetItem(Holdable item)
    {
        slotIcon.sprite = item.GetItemSprite();
        RefreshOccupancy();
    }

    public void DropItem()
    {
        slotIcon.sprite = null;
        RefreshOccupancy();
    }

    public void SetFrameColor(Color frameColor)
    {
        frame.color = frameColor;
        if (selectionAccents != null)
            foreach (var accent in selectionAccents)
                if (accent != null) accent.color = frameColor;
    }

    private void RefreshOccupancy()
    {
        bool occupied = slotIcon.sprite != null;
        slotIcon.enabled = occupied;
        if (emptyMarker != null) emptyMarker.enabled = !occupied;
        if (background != null)
            background.color = occupied
                ? new Color32(25, 40, 49, 235)
                : new Color32(10, 20, 27, 205);
    }
}
