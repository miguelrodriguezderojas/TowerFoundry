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

    protected override bool ClosesOtherInterfaces => false;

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
    private WeaponTechTreeManager weaponTechTree;
    private readonly Dictionary<HandWeaponDefinition, List<HandWeaponCard>> cardsByWeapon = new();
    private readonly HashSet<HandWeaponDefinition> warnedMissingWeapons = new();
    private bool warnedMissingTechTree;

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

    public override bool TryOpenUI()
    {
        Bind();
        return base.TryOpenUI();
    }

    private void Bind()
    {
        cardsByWeapon.Clear();
        foreach(var card in weaponCards)
        {
            if (card == null) continue;
            card.OnWeaponCardClicked += HandleWeaponCardClicked;
            if (card.Definition == null)
            {
                card.SetLocked(true);
                continue;
            }
            if (!cardsByWeapon.TryGetValue(card.Definition, out var cards))
            {
                cards = new List<HandWeaponCard>();
                cardsByWeapon.Add(card.Definition, cards);
            }
            cards.Add(card);
        }
        WeaponTechTreeManager.OnInstanceChanged += BindWeaponTechTree;
        BindWeaponTechTree();
    }

    public override void TryCloseUI()
    {
        Unbind();
        base.TryCloseUI();
    }

    private void Unbind()
    {
        UnbindEconomy();
        WeaponTechTreeManager.OnInstanceChanged -= BindWeaponTechTree;
        UnbindWeaponTechTree();
        foreach (var card in weaponCards)
        {
            if (card == null) continue;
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
        if (isActiveAndEnabled) BindWeaponTechTree();
        if (WeaponTechTreeManager.Instance == null && !warnedMissingTechTree)
        {
            warnedMissingTechTree = true;
            Debug.LogWarning("Armory has no WeaponTechTreeManager. Weapon purchases remain locked.", this);
        }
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
        foreach (var card in weaponCards)
            if (card != null) card.RefreshAvailability(balance, inventoryFull);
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
        WeaponTechTreeManager.OnInstanceChanged -= BindWeaponTechTree;
        UnbindWeaponTechTree();
        base.OnDestroy();
    }

    private void BindWeaponTechTree()
    {
        UnbindWeaponTechTree();
        weaponTechTree = WeaponTechTreeManager.Instance;
        if (weaponTechTree != null)
        {
            weaponTechTree.OnWeaponUnlocked += HandleWeaponUnlocked;
            weaponTechTree.OnTreeConfigured += HandleTreeConfigured;
        }
        HandleTreeConfigured();
    }

    private void UnbindWeaponTechTree()
    {
        if (weaponTechTree != null)
        {
            weaponTechTree.OnWeaponUnlocked -= HandleWeaponUnlocked;
            weaponTechTree.OnTreeConfigured -= HandleTreeConfigured;
        }
        weaponTechTree = null;
    }

    private void HandleTreeConfigured()
    {
        foreach (var entry in cardsByWeapon)
        {
            bool unlocked = weaponTechTree != null && weaponTechTree.IsWeaponUnlocked(entry.Key);
            foreach (var card in entry.Value) card.SetLocked(!unlocked);

            if (weaponTechTree != null && weaponTechTree.IsInitialized &&
                !weaponTechTree.TryGetItem(entry.Key, out _) && warnedMissingWeapons.Add(entry.Key))
                Debug.LogWarning("Armory weapon '" + entry.Key.name + "' has no tech tree node and remains locked.", this);
        }
    }

    private void HandleWeaponUnlocked(WeaponTechTreeItemDefinition item)
    {
        if (item == null || item.Weapon == null || !cardsByWeapon.TryGetValue(item.Weapon, out var cards)) return;
        foreach (var card in cards) card.SetLocked(!weaponTechTree.IsWeaponUnlocked(item.Weapon));
    }

    private void HandleCloseButton()
    {
        Player.Instance.CloseUI();
    }

    private void HandleWeaponCardClicked(HandWeaponDefinition definition)
    {
        if (WeaponTechTreeManager.Instance == null || !WeaponTechTreeManager.Instance.IsWeaponUnlocked(definition)) return;
        OnWeaponCardClicked?.Invoke(definition);
    }

    private void HandleAmmoBuyClicked(HandWeapon weapon)
    {
        OnWeaponAmmoClicked?.Invoke(weapon);
    }
}
