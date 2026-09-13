using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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

    public event Action<HandWeaponDefinition> OnWeaponCardClicked;

    public event Action<HandWeapon> OnWeaponAmmoClicked;

    private List<EquippedWeaponCard> equippedWeapons = new List<EquippedWeaponCard>();

    protected override void Awake()
    {
        base.Awake();
        backdropCloseButton.onClick.AddListener(HandleCloseButton);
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

        if (weapons == null || weapons.Count == 0)
            return;

        foreach (InventoryItem weapon in weapons)
        {
            EquippedWeaponCard equippedWeapon = Instantiate(equippedWeaponsPrefab, equippedWeaponsParent);
            equippedWeapon.LoadData((HandWeapon)weapon.item);
            equippedWeapons.Add(equippedWeapon);
            equippedWeapon.OnWeaponAmmoBought += HandleAmmoBuyClicked;
        }
    }

    public void ClearEquippedWeapons()
    {
        foreach(EquippedWeaponCard equippedWeapon in equippedWeapons)
        {
            equippedWeapon.OnWeaponAmmoBought -= HandleAmmoBuyClicked;
        }

        equippedWeapons.Clear();

        int childCount = equippedWeaponsParent.childCount;

        for (int i = 0; i < childCount; i++)
        {
            Destroy(equippedWeaponsParent.GetChild(i).gameObject);
        }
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