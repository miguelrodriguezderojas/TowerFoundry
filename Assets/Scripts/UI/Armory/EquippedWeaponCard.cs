using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquippedWeaponCard : MonoBehaviour
{
    private HandWeapon weapon;

    [SerializeField]
    private Image weaponIcon;

    [SerializeField]
    private TextMeshProUGUI weaponSlot;

    [SerializeField]
    private TextMeshProUGUI magazineSize;

    [SerializeField]
    private TextMeshProUGUI magazinePrice;

    [SerializeField]
    private Button buyButton;

    public event Action<HandWeapon> OnWeaponAmmoBought;

    private void Awake()
    {
        buyButton.onClick.AddListener(HandleBuyAmmoClicked);
    }

    public void LoadData(HandWeapon weapon)
    {
        this.weapon = weapon;

        weaponIcon.sprite = weapon.GetHandWeaponDefinition().icon;

        weaponSlot.text = ((weapon.inventorySlotIndex) + 1).ToString();

        magazineSize.text = weapon.GetHandWeaponDefinition().magazineSize.ToString();

        magazinePrice.text = weapon.GetHandWeaponDefinition().magazinePrice.ToString();
    }

    private void HandleBuyAmmoClicked()
    {
        OnWeaponAmmoBought?.Invoke(weapon);
    }
}
