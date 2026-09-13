using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquippedWeaponCard : MonoBehaviour
{
    [SerializeField]
    private Image weaponIcon;

    [SerializeField]
    private TextMeshProUGUI weaponSlot;

    public void LoadData(HandWeapon weapon)
    {
        weaponIcon.sprite = weapon.GetHandWeaponDefinition().icon;

        weaponSlot.text = ((weapon.inventorySlotIndex) + 1).ToString();
    }
}
