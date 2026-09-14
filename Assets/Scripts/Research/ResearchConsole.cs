using UnityEngine;

public class ResearchConsole : MonoBehaviour, IInteractable
{
    public bool CanInteract => researchConsoleUI != null;

    [SerializeField] private ResearchConsoleUI researchConsoleUI;

    public void Interact(Player player)
    {
        player.OpenUI(researchConsoleUI);
    }
}
