using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailsUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI itemName;

    [SerializeField]
    private Image itemTypeIcon;

    [SerializeField]
    private TextMeshProUGUI itemTypeName;

    public void LoadItemDetails(Holdable item)
    {
        if(item == null)
        {
            itemName.text = "";
            itemTypeIcon.sprite = null;
            itemTypeName.text = "";
        }
        else
        {
            HoldableTypeData typeData = item.GetTypeData();

            itemName.text = item.InventoryName;
            itemTypeIcon.sprite = typeData.Icon;
            itemTypeName.text = typeData.DisplayName;
        }
    }
}
