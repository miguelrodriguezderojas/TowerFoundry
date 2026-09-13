using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ArmoryUI : CoordinatedUI
{
    [SerializeField]
    private GameObject layout;

    protected override GameObject UIRoot => layout;

    protected override bool ClosesOtherInterfaces => true;

    [SerializeField]
    private List<HandWeaponCard> weaponCards = new List<HandWeaponCard>();

    [SerializeField]
    private EquippedWeaponCard equippedWeaponsPrefab;

    [SerializeField]
    private Transform equippedWeaponsParent;

    [SerializeField] 
    private Button backdropCloseButton;

    [SerializeField] private Button closeButton;
    [SerializeField] private TextMeshProUGUI currentBalance;
    [SerializeField] private TextMeshProUGUI equippedCount;
    [SerializeField] private GameObject emptyEquippedState;
    private PlayerEconomy economy;
    private bool inventoryFull;

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;

    public event Action<HandWeapon> OnWeaponAmmoClicked;

    private List<EquippedWeaponCard> equippedWeapons = new List<EquippedWeaponCard>();

    protected override void Awake()
    {
        base.Awake();
        backdropCloseButton.onClick.AddListener(HandleCloseButton);
        if (closeButton != null) closeButton.onClick.AddListener(HandleCloseButton);
        TryCloseUI();
    }

    private void OnEnable()
    {
        foreach(var card in weaponCards)
        {
            card.OnWeaponCardClicked += HandleWeaponCardClicked;
        }
    }

    private void OnDisable()
    {
        UnbindEconomy();
        foreach (var card in weaponCards)
        {
            card.OnWeaponCardClicked -= HandleWeaponCardClicked;
        }
    }

    public void LoadEquippedWeapons()
    {
        ClearEquippedWeapons();

        List<InventoryItem> weapons = new List<InventoryItem>();

        weapons = PlayerInventory.Instance.GetInventoryWeapons();

        foreach (InventoryItem weapon in weapons)
        {
            EquippedWeaponCard equippedWeapon = Instantiate(equippedWeaponsPrefab, equippedWeaponsParent);
            equippedWeapon.LoadData((HandWeapon)weapon.item);
            equippedWeapons.Add(equippedWeapon);
            equippedWeapon.OnWeaponAmmoBought += HandleAmmoBuyClicked;
        }
        if (emptyEquippedState != null) emptyEquippedState.SetActive(equippedWeapons.Count == 0);
        if (equippedCount != null) equippedCount.text = $"{equippedWeapons.Count:00} WEAPONS CONNECTED";
        inventoryFull = PlayerInventory.Instance.IsInventoryFull();
        RefreshBalance(PlayerEconomy.Instance != null ? PlayerEconomy.Instance.AvailableBalance : 0);
    }

    public void ClearEquippedWeapons()
    {
        foreach(EquippedWeaponCard equippedWeapon in equippedWeapons)
        {
            equippedWeapon.OnWeaponAmmoBought -= HandleAmmoBuyClicked;
            equippedWeapon.gameObject.SetActive(false);
            Destroy(equippedWeapon.gameObject);
        }

        equippedWeapons.Clear();

    }

    protected override void OnVisibilityChanged(bool visible)
    {
        UnbindEconomy();
        if (!visible) return;
        economy = PlayerEconomy.Instance;
        if (economy != null) economy.OnAvailableBalanceChanged += RefreshBalance;
        RefreshBalance(economy != null ? economy.AvailableBalance : 0);
    }

    private void UnbindEconomy()
    {
        if (economy != null) economy.OnAvailableBalanceChanged -= RefreshBalance;
        economy = null;
    }

    private void RefreshBalance(int balance)
    {
        if (currentBalance != null) currentBalance.text = balance.ToString();
        foreach (var card in weaponCards) card.RefreshAvailability(balance, inventoryFull);
        foreach (var card in equippedWeapons) card.RefreshAvailability(balance);
    }

    public void RefreshPurchasedAmmo(HandWeapon weapon)
    {
        foreach (var card in equippedWeapons)
            if (card.Weapon == weapon) card.ShowMagazinePurchased();
    }

    protected override void OnDestroy()
    {
        UnbindEconomy();
        base.OnDestroy();
    }

    private void HandleCloseButton()
    {
        Player.Instance.CloseUI();
    }

    private void HandleWeaponCardClicked(HandWeaponDefinition definition)
    {
        OnWeaponCardClicked?.Invoke(definition);
    }

    private void HandleAmmoBuyClicked(HandWeapon weapon)
    {
        OnWeaponAmmoClicked?.Invoke(weapon);
    }
}
