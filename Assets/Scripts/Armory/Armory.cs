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
        if (PlayerInventory.Instance.IsInventoryFull())
            return;

        if (!PlayerEconomy.Instance.CanAfford(definition.price))
            return;

        BuyWeapon(definition);
    }

    private void BuyWeapon(HandWeaponDefinition definition)
    {
        PlayerEconomy.Instance.TrySpend(definition.price);

        HandWeapon weapon = Instantiate(definition.prefab);

        weapon.PickUpItem(Player.Instance);

        Player.Instance.CloseUI();
    }
}
