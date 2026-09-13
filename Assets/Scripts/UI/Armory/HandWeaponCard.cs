using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandWeaponCard : MonoBehaviour
{
    [SerializeField]
    private HandWeaponDefinition definition;

    [SerializeField]
    private Image weaponIcon;

    [SerializeField]
    private TextMeshProUGUI weaponName;

    [SerializeField]
    private TextMeshProUGUI weaponPrice;

    [SerializeField]
    private Button weaponButton;

    [SerializeField] private TextMeshProUGUI weaponDetails;
    [SerializeField] private TextMeshProUGUI purchaseStatus;
    [SerializeField] private Image stateIndicator;

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;

    private void Awake()
    {
        LoadData();

        weaponButton.onClick.AddListener(HandleWeaponButtonClicked);
    }

    private void LoadData()
    {
        if (definition == null)
            return;

        weaponIcon.sprite = definition.icon;

        weaponName.text = definition.weaponName;

        weaponPrice.text = definition.price.ToString();
        if (weaponDetails != null)
            weaponDetails.text = $"{definition.fireMode.ToString().ToUpperInvariant()}  /  {definition.magazineSize} ROUNDS";
    }

    public void RefreshAvailability(int balance, bool inventoryFull)
    {
        LoadData();
        bool affordable = definition != null && definition.price >= 0 && balance >= definition.price;
        weaponButton.interactable = definition != null && affordable && !inventoryFull;
        Color color = weaponButton.interactable ? new Color32(97, 224, 194, 255) : new Color32(255, 184, 89, 255);
        if (purchaseStatus != null)
        {
            purchaseStatus.text = definition == null ? "UNAVAILABLE" : inventoryFull ? "INVENTORY FULL" : affordable ? "BUY & EQUIP  >" : "INSUFFICIENT FUNDS";
            purchaseStatus.color = color;
        }
        if (stateIndicator != null) stateIndicator.color = color;
    }

    private void HandleWeaponButtonClicked()
    {
        if (!weaponButton.interactable || definition == null) return;
        OnWeaponCardClicked?.Invoke(definition);
    }
}
