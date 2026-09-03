using UnityEngine;

public class BaseConsole : MonoBehaviour, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private BaseConsoleUI baseConsoleUI;

    public void Interact(Player player)
    {
        player.OpenUI(baseConsoleUI);
    }
}
