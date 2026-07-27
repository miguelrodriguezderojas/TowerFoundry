using UnityEngine;

public class WorldModule : Holdable, IInteractable
{
    public bool CanInteract => true;

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
    }
}
