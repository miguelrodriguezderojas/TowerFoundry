using UnityEngine;

public class Armory : MonoBehaviour, IInteractable
{
    [SerializeField]
    private ArmoryUI armoryUI;

    public bool CanInteract => true;

    private void Start()
    {
        if (armoryUI != null)
        {
            armoryUI.OnWeaponCardClicked += HandleWeaponCardClicked;

            armoryUI.OnWeaponAmmoClicked += HandleWeaponAmmoClicked;
        }
    }

    public void Interact(Player player)
    {
        player.OpenUI(armoryUI);
    }

    private void HandleWeaponCardClicked(HandWeaponDefinition definition)
    {
        if (!IsWeaponUnlocked(definition)) return;
        var owned = PlayerInventory.Instance.FindWeapon(definition);
        if (owned != null)
        {
            PlayerInventory.Instance.TryEquipItem(owned);
            return;
        }
        TryBuyWeapon(definition);
    }

    private void TryBuyWeapon(HandWeaponDefinition definition)
    {
        if (!IsWeaponUnlocked(definition))
            return;

        if (PlayerInventory.Instance.IsInventoryFull())
            return;

        if (!PlayerEconomy.Instance.CanAfford(definition.price))
            return;

        BuyWeapon(definition);
    }

    private void BuyWeapon(HandWeaponDefinition definition)
    {
        if (!IsWeaponUnlocked(definition))
            return;

        if (!PlayerEconomy.Instance.TrySpend(definition.price)) return;

        HandWeapon weapon = Instantiate(definition.prefab);

        weapon.PickUpItem(Player.Instance);

        armoryUI.LoadEquippedWeapons();

        //Player.Instance.CloseUI();
    }

    private static bool IsWeaponUnlocked(HandWeaponDefinition definition)
    {
        return WeaponTechTreeManager.Instance != null &&
            WeaponTechTreeManager.Instance.IsWeaponUnlocked(definition);
    }

    private void HandleWeaponAmmoClicked(HandWeapon weapon)
    {
        TryBuyMagazine(weapon);
    }

    private void TryBuyMagazine(HandWeapon weapon)
    {
        if (!PlayerEconomy.Instance.CanAfford(weapon.GetHandWeaponDefinition().magazinePrice))
            return;

        BuyMagazine(weapon);
    }

    private void BuyMagazine(HandWeapon weapon)
    {
        if (!PlayerEconomy.Instance.TrySpend(weapon.GetHandWeaponDefinition().magazinePrice))
            return;

        weapon.AddMagazine();
        armoryUI.RefreshPurchasedAmmo(weapon);
    }

    private void OnDestroy()
    {
        if (armoryUI == null) return;
        armoryUI.OnWeaponCardClicked -= HandleWeaponCardClicked;
        armoryUI.OnWeaponAmmoClicked -= HandleWeaponAmmoClicked;
    }
}
