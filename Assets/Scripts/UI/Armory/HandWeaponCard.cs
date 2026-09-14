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

    public HandWeaponDefinition Definition => definition;
    public bool IsLocked { get; private set; } = true;
    private int availableBalance;
    private bool inventoryIsFull;

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;

    private void Awake()
    {
        RefreshAvailability(availableBalance, inventoryIsFull);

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

    public void SetLocked(bool locked)
    {
        IsLocked = locked;
        RefreshAvailability(availableBalance, inventoryIsFull);
    }

    public void RefreshAvailability(int balance, bool inventoryFull)
    {
        availableBalance = balance;
        inventoryIsFull = inventoryFull;
        LoadData();
        bool affordable = definition != null && definition.price >= 0 && balance >= definition.price;
        weaponButton.interactable = !IsLocked && definition != null && affordable && !inventoryFull;
        Color color = IsLocked ? new Color32(255, 121, 108, 255) : weaponButton.interactable ? new Color32(97, 224, 194, 255) : new Color32(255, 184, 89, 255);
        if (purchaseStatus != null)
        {
            purchaseStatus.text = definition == null ? "UNAVAILABLE" : IsLocked ? "LOCKED" : inventoryFull ? "INVENTORY FULL" : affordable ? "BUY & EQUIP  >" : "INSUFFICIENT FUNDS";
            purchaseStatus.color = color;
        }
        if (stateIndicator != null) stateIndicator.color = color;
    }

    private void HandleWeaponButtonClicked()
    {
        if (IsLocked || !weaponButton.interactable || definition == null) return;
        OnWeaponCardClicked?.Invoke(definition);
    }
}
