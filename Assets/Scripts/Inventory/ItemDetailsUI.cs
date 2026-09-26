using TMPro;
using Unity.VisualScripting;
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
            gameObject.SetActive(false);
            itemName.text = "";
            itemTypeIcon.enabled = false;
            itemTypeIcon.sprite = null;
            itemTypeName.text = "";
        }
        else
        {
            HoldableTypeData typeData = item.GetTypeData();

            gameObject.SetActive(true);
            itemName.text = item.InventoryName;
            itemTypeIcon.enabled = true;
            itemTypeIcon.sprite = typeData.Icon;
            itemTypeName.text = typeData.DisplayName;
        }
    }
}
