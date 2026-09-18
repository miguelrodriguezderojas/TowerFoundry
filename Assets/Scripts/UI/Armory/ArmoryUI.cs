using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ArmoryUI : CoordinatedUI
{
    [SerializeField] private GameObject layout;
    protected override GameObject UIRoot => layout;
    protected override bool ClosesOtherInterfaces => false;

    [SerializeField] private HandWeaponCard weaponCardPrefab;
    [SerializeField] private Transform weaponCardsParent;
    [SerializeField] private EquippedWeaponCard equippedWeaponsPrefab;
    [SerializeField] private Transform equippedWeaponsParent;
    [SerializeField] private Button backdropCloseButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private TextMeshProUGUI currentBalance;
    [SerializeField] private TextMeshProUGUI equippedCount;
    [SerializeField] private GameObject emptyEquippedState;

    private readonly List<HandWeaponCard> weaponCards = new();
    private readonly List<EquippedWeaponCard> equippedWeapons = new();
    private PlayerEconomy economy;
    private PlayerInventory inventory;
    private bool inventoryFull;
    private WeaponTechTreeManager weaponTechTree;
    private bool initialized;
    private bool warnedMissingTechTree;

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;
    public event Action<HandWeapon> OnWeaponAmmoClicked;

    protected override void Awake()
    {
        base.Awake();
        if (backdropCloseButton != null) backdropCloseButton.onClick.AddListener(HandleCloseButton);
        if (closeButton != null) closeButton.onClick.AddListener(HandleCloseButton);
        initialized = true;
        TryCloseUI();
    }

    private void OnEnable()
    {
        WeaponTechTreeManager.OnInstanceChanged += BindWeaponTechTree;
        BindWeaponTechTree();
        if (initialized && layout != null && layout.activeSelf) OnVisibilityChanged(true);
    }

    private void OnDisable()
    {
        WeaponTechTreeManager.OnInstanceChanged -= BindWeaponTechTree;
        UnbindWeaponTechTree();
        UnbindPlayer();
    }

    public void LoadEquippedWeapons()
    {
        ClearEquippedWeapons();
        var playerInventory = PlayerInventory.Instance;
        if (playerInventory != null)
            foreach (var weapon in playerInventory.GetInventoryWeapons())
            {
                var card = Instantiate(equippedWeaponsPrefab, equippedWeaponsParent);
                card.LoadData((HandWeapon)weapon.item);
                card.OnWeaponAmmoBought += HandleAmmoBuyClicked;
                equippedWeapons.Add(card);
            }
        if (emptyEquippedState != null) emptyEquippedState.SetActive(equippedWeapons.Count == 0);
        if (equippedCount != null) equippedCount.text = $"{equippedWeapons.Count:00} WEAPONS CONNECTED";
        RefreshInventoryState();
    }

    public void ClearEquippedWeapons()
    {
        foreach (var card in equippedWeapons)
        {
            if (card == null) continue;
            card.OnWeaponAmmoBought -= HandleAmmoBuyClicked;
            card.LoadData(null);
            card.gameObject.SetActive(false);
            DestroyCard(card.gameObject);
        }
        equippedWeapons.Clear();
    }

    protected override void OnVisibilityChanged(bool visible)
    {
        UnbindPlayer();
        if (!visible || !initialized || !isActiveAndEnabled) return;
        if (weaponTechTree == null && !warnedMissingTechTree)
        {
            warnedMissingTechTree = true;
            Debug.LogWarning("Armory has no WeaponTechTreeManager. Waiting for the weapon catalog.", this);
        }
        economy = PlayerEconomy.Instance;
        if (economy != null) economy.OnAvailableBalanceChanged += RefreshBalance;
        inventory = PlayerInventory.Instance;
        if (inventory != null)
        {
            inventory.OnPickedUpItem += HandlePickedUpItem;
            inventory.OnDroppedItem += HandleDroppedItem;
            inventory.OnSlotSelected += HandleSlotSelected;
        }
        LoadEquippedWeapons();
        RefreshTechnology();
    }

    private void UnbindPlayer()
    {
        if (economy != null) economy.OnAvailableBalanceChanged -= RefreshBalance;
        economy = null;
        if (inventory != null)
        {
            inventory.OnPickedUpItem -= HandlePickedUpItem;
            inventory.OnDroppedItem -= HandleDroppedItem;
            inventory.OnSlotSelected -= HandleSlotSelected;
        }
        inventory = null;
    }

    private void HandlePickedUpItem(Holdable _, int slot) => LoadEquippedWeapons();
    private void HandleDroppedItem(int _) => LoadEquippedWeapons();
    private void HandleSlotSelected(int _) => RefreshInventoryState();

    private void RefreshInventoryState()
    {
        var playerInventory = PlayerInventory.Instance;
        inventoryFull = playerInventory != null && playerInventory.IsInventoryFull();
        foreach (var card in weaponCards)
            card.SetOwnership(playerInventory != null ? playerInventory.FindWeapon(card.Definition) : null);
        RefreshBalance(PlayerEconomy.Instance != null ? PlayerEconomy.Instance.AvailableBalance : 0);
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

    private void BindWeaponTechTree()
    {
        UnbindWeaponTechTree();
        weaponTechTree = WeaponTechTreeManager.Instance;
        if (weaponTechTree != null)
        {
            weaponTechTree.OnWeaponUnlocked += HandleWeaponUnlocked;
            weaponTechTree.OnTreeConfigured += RebuildWeaponCards;
        }
        RebuildWeaponCards();
    }

    private void UnbindWeaponTechTree()
    {
        if (weaponTechTree != null)
        {
            weaponTechTree.OnWeaponUnlocked -= HandleWeaponUnlocked;
            weaponTechTree.OnTreeConfigured -= RebuildWeaponCards;
        }
        weaponTechTree = null;
    }

    private void ClearWeaponCards()
    {
        foreach (var card in weaponCards)
        {
            if (card == null) continue;
            card.OnWeaponCardClicked -= HandleWeaponCardClicked;
            card.gameObject.SetActive(false);
            DestroyCard(card.gameObject);
        }
        weaponCards.Clear();
    }

    private void RebuildWeaponCards()
    {
        ClearWeaponCards();
        if (weaponTechTree == null || !weaponTechTree.IsInitialized) return;
        if (weaponCardPrefab == null || weaponCardsParent == null)
        {
            Debug.LogError("Armory requires a WeaponCard prefab and a catalog container.", this);
            return;
        }
        foreach (var item in weaponTechTree.Items)
        {
            var card = Instantiate(weaponCardPrefab, weaponCardsParent);
            card.Initialize(item);
            card.OnWeaponCardClicked += HandleWeaponCardClicked;
            card.gameObject.SetActive(true);
            weaponCards.Add(card);
        }
        RefreshTechnology();
        // Inventory is initialized by the game bootstrap, which may run after the tree.
        if (inventory != null) RefreshInventoryState();
    }

    private void RefreshTechnology()
    {
        foreach (var card in weaponCards) card.RefreshTechnology(weaponTechTree);
    }

    private static void DestroyCard(GameObject card)
    {
        if (Application.isPlaying) Destroy(card);
        else DestroyImmediate(card); // Also support the isolated editor preview/validation.
    }

    // Every dependent node may change eligibility, not only the node just unlocked.
    private void HandleWeaponUnlocked(WeaponTechTreeItemDefinition _) => RefreshTechnology();

    private void HandleCloseButton()
    {
        if (Player.Instance != null) Player.Instance.CloseUI();
        else TryCloseUI();
    }

    private void HandleWeaponCardClicked(HandWeaponDefinition definition)
    {
        if (weaponTechTree == null || !weaponTechTree.IsWeaponUnlocked(definition)) return;
        OnWeaponCardClicked?.Invoke(definition);
    }

    private void HandleAmmoBuyClicked(HandWeapon weapon) => OnWeaponAmmoClicked?.Invoke(weapon);

    protected override void OnDestroy()
    {
        WeaponTechTreeManager.OnInstanceChanged -= BindWeaponTechTree;
        UnbindWeaponTechTree();
        UnbindPlayer();
        if (backdropCloseButton != null) backdropCloseButton.onClick.RemoveListener(HandleCloseButton);
        if (closeButton != null) closeButton.onClick.RemoveListener(HandleCloseButton);
        base.OnDestroy();
    }
}
