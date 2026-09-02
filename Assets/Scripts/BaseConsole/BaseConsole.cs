using UnityEngine;

public class BaseConsole : MonoBehaviour, IInteractable
{
    public bool CanInteract => throw new System.NotImplementedException();

    public void Interact(Player player)
    {
        throw new System.NotImplementedException();
    }
}
