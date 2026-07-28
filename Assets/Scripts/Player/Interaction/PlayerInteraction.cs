using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction
{
    private Player player;

    private Camera playerCamera;

    private IInteractable currentInteractable;

    private IHighlightable currentHighlighted;

    private Turret currentTurret;

    private float interactionDistance = 2f;

    private LayerMask interactionMask;

    private LayerMask turretMask;

    public PlayerInteraction(Player player, 
        Camera playerCamera,
        float interactionDistance,
        LayerMask interactionMask)
    {
        this.player = player;
        this.playerCamera = playerCamera;
        this.interactionDistance = interactionDistance;
        this.interactionMask = interactionMask;

        BindInputs();
    }

    private void BindInputs()
    {
        InputManager.Instance.Actions.Player.Interact.performed += InteractRequest;
    }

    private void InteractRequest(InputAction.CallbackContext ctx)
    {
        if (currentInteractable == null) return;

        if (!currentInteractable.CanInteract) return;

        currentInteractable.Interact(player);
    }

    public void Tick()
    {
        TryFindInteractable();
    }

    public void TryFindInteractable()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask))
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }

        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

        bool interactableFound = interactable != null;

        if (!interactableFound)
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }

        if (!interactable.CanInteract)
        {
            SetCurrentHighlightable(null);
            currentInteractable = null;
            return;
        }

        SetCurrentHighlightable(hit.collider.GetComponentInParent<IHighlightable>());

        currentInteractable = interactable;
    }

    private void SetCurrentHighlightable(IHighlightable highlightable)
    {
        //si el item es el mismo, no hacemos nada
        if (highlightable == currentHighlighted)
            return;

        //si es distinto, siempre vamos a querer apagar el anterior si no era null
        if (currentHighlighted != null)
            currentHighlighted.Highlight(false);

        //si es distinto y el nuevo no es null, encendemos el nuevo
        if (highlightable != null)
            highlightable.Highlight(true);

        //si es distinto, siempre asignamos el nuevo item
        currentHighlighted = highlightable;
    }

    private void TryFindTurret()
    {
        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, turretMask))
        {
            return;
        }
    }
}
