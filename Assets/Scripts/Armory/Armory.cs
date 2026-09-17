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
        armoryUI.LoadEquippedWeapons();
        player.OpenUI(armoryUI);
    }

    private void HandleWeaponCardClicked(HandWeaponDefinition definition)
    {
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

        PlayerEconomy.Instance.TrySpend(definition.price);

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
