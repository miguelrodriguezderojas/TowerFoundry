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

    [SerializeField] private TextMeshProUGUI weaponName;
    [SerializeField] private TextMeshProUGUI currentAmmo;
    [SerializeField] private TextMeshProUGUI reserveAmmo;
    [SerializeField] private TextMeshProUGUI ammoStatus;
    [SerializeField] private TextMeshProUGUI purchaseStatus;
    [SerializeField] private Image stateIndicator;

    public HandWeapon Weapon => weapon;
    private float purchaseFeedbackUntil;
    private int balance;

    public event Action<HandWeapon> OnWeaponAmmoBought;

    private void Awake()
    {
        buyButton.onClick.AddListener(HandleBuyAmmoClicked);
    }

    public void LoadData(HandWeapon weapon)
    {
        UnbindWeapon();
        this.weapon = weapon;
        purchaseFeedbackUntil = 0;
        if (weapon == null) return;
        if (isActiveAndEnabled) BindWeapon();

        weaponIcon.sprite = weapon.GetHandWeaponDefinition().HoldableSprite;

        weaponSlot.text = $"SLOT {weapon.inventorySlotIndex + 1:00}";

        magazineSize.text = $"+{weapon.GetHandWeaponDefinition().magazineSize} ROUNDS / MAG";

        magazinePrice.text = weapon.GetHandWeaponDefinition().magazinePrice.ToString();
        if (weaponName != null) weaponName.text = weapon.GetHandWeaponDefinition().HoldableName;
        RefreshAmmo();
        RefreshAvailability(PlayerEconomy.Instance != null ? PlayerEconomy.Instance.AvailableBalance : 0);
    }

    private void OnEnable() { BindWeapon(); RefreshAmmo(); }
    private void OnDisable() => UnbindWeapon();
    private void BindWeapon()
    {
        if (weapon == null) return;
        weapon.OnWeaponUpdated -= HandleWeaponUpdated;
        weapon.OnWeaponUpdated += HandleWeaponUpdated;
    }
    private void UnbindWeapon()
    {
        if (weapon != null) weapon.OnWeaponUpdated -= HandleWeaponUpdated;
    }
    private void HandleWeaponUpdated(HandWeapon updated) => RefreshAmmo();

    public void RefreshAmmo()
    {
        if (weapon == null) return;
        int loaded = weapon.GetAmmoInMagazine();
        int reserve = weapon.GetAmmoInReserve();
        int capacity = weapon.GetHandWeaponDefinition().magazineSize;
        if (currentAmmo != null) currentAmmo.text = $"{loaded} <size=60%>/ {capacity}</size>";
        if (reserveAmmo != null) reserveAmmo.text = $"{reserve} <size=70%>RESERVE</size>";
        bool empty = loaded + reserve == 0;
        bool low = loaded + reserve <= capacity;
        Color color = empty ? new Color32(255, 121, 108, 255) : low ? new Color32(255, 184, 89, 255) : new Color32(97, 224, 194, 255);
        if (currentAmmo != null) currentAmmo.color = color;
        if (stateIndicator != null) stateIndicator.color = color;
        if (ammoStatus != null)
        {
            ammoStatus.text = empty ? "NO AMMUNITION" : loaded == 0 ? "RELOAD REQUIRED" : low ? "LOW AMMUNITION" : "COMBAT READY";
            ammoStatus.color = color;
        }
    }

    public void RefreshAvailability(int availableBalance)
    {
        balance = availableBalance;
        int price = weapon != null ? weapon.GetHandWeaponDefinition().magazinePrice : -1;
        buyButton.interactable = price >= 0 && balance >= price;
        if (purchaseStatus == null) return;
        bool purchased = Time.unscaledTime < purchaseFeedbackUntil;
        purchaseStatus.text = purchased ? "MAGAZINE ADDED" : buyButton.interactable ? "BUY MAGAZINE  >" : "INSUFFICIENT FUNDS";
        purchaseStatus.color = purchased || buyButton.interactable ? new Color32(97, 224, 194, 255) : new Color32(255, 184, 89, 255);
    }

    public void ShowMagazinePurchased()
    {
        RefreshAmmo();
        purchaseFeedbackUntil = Time.unscaledTime + 1.5f;
        RefreshAvailability(balance);
    }

    private void Update()
    {
        if (purchaseFeedbackUntil <= 0 || Time.unscaledTime < purchaseFeedbackUntil) return;
        purchaseFeedbackUntil = 0;
        RefreshAvailability(balance);
    }

    private void HandleBuyAmmoClicked()
    {
        if (weapon == null || !buyButton.interactable) return;
        OnWeaponAmmoBought?.Invoke(weapon);
    }
}
