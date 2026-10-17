using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Presentation and action for a single node of the FPS weapon tree.</summary>
public class HandWeaponCard : MonoBehaviour
{
    [SerializeField] private Image weaponIcon;
    [SerializeField] private TextMeshProUGUI weaponName;
    [SerializeField] private TextMeshProUGUI weaponPrice;
    [SerializeField] private Button weaponButton;
    [SerializeField] private TextMeshProUGUI weaponDetails;
    [SerializeField] private TextMeshProUGUI purchaseStatus;
    [SerializeField] private Image stateIndicator;

    public WeaponTechTreeItemDefinition Item { get; private set; }
    public HandWeaponDefinition Definition => Item != null ? Item.Weapon : null;
    public WeaponTechTreeItemState State { get; private set; } = WeaponTechTreeItemState.Locked;
    public bool IsLocked => State != WeaponTechTreeItemState.Unlocked;
    private string requirementsText = "TECHNOLOGY UNAVAILABLE";
    private int availableBalance;
    private bool inventoryIsFull;
    private bool owned;
    private bool equipped;

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;

    private void Awake()
    {
        weaponButton.onClick.AddListener(HandleWeaponButtonClicked);
        RefreshAvailability(availableBalance, inventoryIsFull);
    }

    public void Initialize(WeaponTechTreeItemDefinition item)
    {
        Item = item;
        owned = equipped = false;
        State = WeaponTechTreeItemState.Locked;
        RefreshAvailability(availableBalance, inventoryIsFull);
    }

    public void RefreshTechnology(WeaponTechTreeManager tree)
    {
        State = tree != null ? tree.GetItemState(Item) : WeaponTechTreeItemState.Locked;
        var names = new List<string>();
        if (tree != null && State == WeaponTechTreeItemState.Locked)
            foreach (var prerequisite in tree.GetMissingPrerequisites(Item))
                names.Add(prerequisite.Weapon.HoldableName.ToUpperInvariant());
        requirementsText = names.Count > 0 ? "REQUIRES: " + string.Join(" + ", names) : "TECHNOLOGY UNAVAILABLE";
        RefreshAvailability(availableBalance, inventoryIsFull);
    }

    public void SetOwnership(HandWeapon weapon)
    {
        owned = weapon != null;
        equipped = owned && weapon.isHeld;
        RefreshAvailability(availableBalance, inventoryIsFull);
    }

    public void RefreshAvailability(int balance, bool inventoryFull)
    {
        availableBalance = balance;
        inventoryIsFull = inventoryFull;
        var definition = Definition;
        weaponIcon.sprite = definition != null ? definition.HoldableSprite : null;
        weaponName.text = definition != null ? definition.HoldableName : "WEAPON";
        weaponPrice.text = !IsLocked && definition != null ? definition.price.ToString() : string.Empty;
        bool affordable = definition != null && definition.price >= 0 && balance >= definition.price;
        weaponButton.interactable = !IsLocked && definition != null && !equipped && (owned || affordable && !inventoryFull);
        bool blueprint = State == WeaponTechTreeItemState.Available;
        Color color = blueprint ? new Color32(110, 194, 255, 255) : IsLocked ? new Color32(255, 121, 108, 255) :
            equipped || weaponButton.interactable ? new Color32(97, 224, 194, 255) : new Color32(255, 184, 89, 255);
        if (weaponDetails != null)
        {
            weaponDetails.text = blueprint ? "Available through\nResearch Console" : IsLocked ? requirementsText :
                $"{definition.fireMode.ToString().ToUpperInvariant()}  /  {definition.magazineSize} ROUNDS";
            weaponDetails.color = IsLocked ? color : new Color32(155, 177, 188, 255);
        }
        if (purchaseStatus != null)
        {
            purchaseStatus.text = definition == null ? "UNAVAILABLE" : blueprint ? "BLUEPRINT REQUIRED" : IsLocked ? "LOCKED" :
                equipped ? "EQUIPPED" : owned ? "EQUIP  >" : inventoryFull ? "INVENTORY FULL" : affordable ? "BUY & EQUIP  >" : "INSUFFICIENT FUNDS";
            purchaseStatus.color = color;
        }
        if (stateIndicator != null) stateIndicator.color = color;
    }

    private void HandleWeaponButtonClicked()
    {
        if (IsLocked || !weaponButton.interactable || Definition == null) return;
        OnWeaponCardClicked?.Invoke(Definition);
    }

    private void OnDestroy()
    {
        if (weaponButton != null) weaponButton.onClick.RemoveListener(HandleWeaponButtonClicked);
    }
}
