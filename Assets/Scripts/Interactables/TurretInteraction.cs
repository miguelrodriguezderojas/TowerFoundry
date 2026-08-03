using UnityEngine;

public class TurretInteraction : MonoBehaviour, IInteractable
{
    public bool CanInteract => true;

    public void Interact(Player player)
    {
        throw new System.NotImplementedException();
    }
}
