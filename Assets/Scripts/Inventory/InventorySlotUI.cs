using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField]
    private Image slotIcon;

    [SerializeField]
    private Image itemTypeIcon;

    [SerializeField]
    private Image frame;

    [SerializeField] private Image background;
    [SerializeField] private Image emptyMarker;
    [SerializeField] private Image[] selectionAccents;

    private Holdable currentItem;
    private InventoryItemDetails details;
    private Image detailsPlate;
    private TextMeshProUGUI detailsText;
    private Vector2 originalIconOffsetMin;

    private void Awake()
    {
        originalIconOffsetMin = slotIcon.rectTransform.offsetMin;
        CreateDetailsPlate();
    }

    private void OnEnable()
    {
        BindDetails();
        RefreshOccupancy();
    }

    private void OnDisable() => UnbindDetails();
    private void OnDestroy() => UnbindDetails();

    private void LateUpdate()
    {
        // Unity object destruction has no inventory event. Only check lifetime here;
        // quantities themselves are refreshed exclusively through their source events.
        if (!ReferenceEquals(currentItem, null) && currentItem == null)
            DropItem();
    }

    public void SetItem(Holdable item)
    {
        UnbindDetails();
        currentItem = item;
        slotIcon.sprite = item != null ? item.GetItemSprite() : null;
        itemTypeIcon.sprite = item != null ? item.GetTypeData().Icon : null;
        if (isActiveAndEnabled) BindDetails();
        RefreshOccupancy();
    }

    public void DropItem()
    {
        UnbindDetails();
        currentItem = null;
        slotIcon.sprite = null;
        itemTypeIcon.sprite = null;
        RefreshDetails();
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
        itemTypeIcon.enabled = occupied;
        if (emptyMarker != null) emptyMarker.enabled = !occupied;
        if (background != null)
            background.color = occupied
                ? new Color32(25, 40, 49, 235)
                : new Color32(10, 20, 27, 205);
    }

    private void BindDetails()
    {
        UnbindDetails();
        if (currentItem != null)
            details = InventoryItemDetails.Bind(currentItem, RefreshDetails);
        RefreshDetails();
    }

    private void UnbindDetails()
    {
        details?.Dispose();
        details = null;
    }

    private void RefreshDetails()
    {
        if (detailsPlate == null) return;
        bool visible = currentItem != null && details != null;
        detailsPlate.gameObject.SetActive(visible);
        detailsText.text = visible ? details.Text : string.Empty;

        // Keep the icon above the footer, without changing the slot dimensions.
        //slotIcon.rectTransform.offsetMin = visible
        //    ? new Vector2(originalIconOffsetMin.x, Mathf.Max(originalIconOffsetMin.y, 22))
        //    : originalIconOffsetMin;

        // The lower selection LED shares this space; the frame and top strip remain visible.
        if (selectionAccents != null && selectionAccents.Length > 1 && selectionAccents[1] != null)
            selectionAccents[1].enabled = !visible;
    }

    private void CreateDetailsPlate()
    {
        // Build once for existing scene slots as well as prefab instances.
        var existingLabel = GetComponentInChildren<TextMeshProUGUI>(true);
        detailsPlate = new GameObject("ItemDetails", typeof(RectTransform), typeof(Image))
            .GetComponent<Image>();
        detailsPlate.transform.SetParent(transform, false);
        detailsPlate.gameObject.layer = gameObject.layer;
        detailsPlate.sprite = frame.sprite;
        detailsPlate.type = frame.type;
        detailsPlate.color = new Color32(10, 20, 27, 245);
        detailsPlate.raycastTarget = false;
        var rect = detailsPlate.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.right;
        rect.pivot = Vector2.zero;
        rect.offsetMin = new Vector2(28, 4);
        rect.offsetMax = new Vector2(-4, 22);

        detailsText = new GameObject("Value", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        detailsText.transform.SetParent(rect, false);
        detailsText.gameObject.layer = gameObject.layer;
        detailsText.font = existingLabel != null ? existingLabel.font : TMP_Settings.defaultFontAsset;
        detailsText.fontSize = 11;
        detailsText.enableAutoSizing = true;
        detailsText.fontSizeMin = 8;
        detailsText.fontSizeMax = 11;
        detailsText.fontStyle = FontStyles.Normal;
        detailsText.alignment = TextAlignmentOptions.MidlineRight;
        detailsText.textWrappingMode = TextWrappingModes.NoWrap;
        detailsText.overflowMode = TextOverflowModes.Ellipsis;
        detailsText.color = new Color32(219, 237, 239, 255);
        detailsText.raycastTarget = false;
        detailsText.rectTransform.anchorMin = Vector2.zero;
        detailsText.rectTransform.anchorMax = Vector2.one;
        detailsText.rectTransform.offsetMin = new Vector2(2, 0);
        detailsText.rectTransform.offsetMax = new Vector2(-3, 0);
        detailsPlate.gameObject.SetActive(false);
    }
}
