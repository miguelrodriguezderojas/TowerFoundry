using UnityEngine;

public class PipeWrench : Holdable, IInteractable
{
    public bool CanInteract => true;

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
    }
}
