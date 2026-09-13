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

    }

    private void TryBuyWeapon(HandWeaponDefinition definition)
    {
        if (PlayerInventory.Instance.IsInventoryFull())
            return;
    }

    private void BuyWeapon()
    {

    }
}
