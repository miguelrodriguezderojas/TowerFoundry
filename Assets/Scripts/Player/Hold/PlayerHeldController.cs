using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHeldController
{
    public Transform holdParent;

    private Transform dropOrigin;

    private Holdable currentHeldItem;

    [HideInInspector]
    public Player player;

    private bool canInteract = true;

    public PlayerHeldController(Player player, Transform holdParent, Transform dropOrigin)
    {
        this.player = player;
        this.holdParent = holdParent;
        this.dropOrigin = dropOrigin;

        BindInputs();
    }

    private void BindInputs()
    {
        InputManager.Instance.Actions.Player.PrimaryUse.performed += UseItemRequest;
        InputManager.Instance.Actions.Player.SecondaryUse.performed += AlternativeUseItemRequest;

        InputManager.Instance.Actions.Player.PrimaryUse.canceled += CancelUseItemRequest;
        InputManager.Instance.Actions.Player.SecondaryUse.canceled += CancelAlternativeUseItemRequest;
    }

    private void UseItemRequest(InputAction.CallbackContext ctx)
    {
        if (!canInteract)
            return;

        if (currentHeldItem == null) return;
        currentHeldItem.UseItem(player);
    }

    private void CancelUseItemRequest(InputAction.CallbackContext ctx)
    {
        if (currentHeldItem == null) return;
        currentHeldItem.CancelUseItem(player);
    }

    private void AlternativeUseItemRequest(InputAction.CallbackContext ctx)
    {
        if (!canInteract)
            return;

        if (currentHeldItem == null) return;
        currentHeldItem.AlternativeUseItem(player);
    }

    private void CancelAlternativeUseItemRequest(InputAction.CallbackContext ctx)
    {
        if (currentHeldItem == null) return;
        currentHeldItem.CancelAlternativeUseItem(player);
    }

    public void PickUpItem(Holdable holdable)
    {
        //if (!canInteract)
        //    return;

        //if (currentHeldItem != null)
        //{
        //    UnequipItem(true);
        //}

        //currentHeldItem = holdable;

        holdable.transform.SetParent(holdParent);

        //holdParent.localPosition = holdable.holdOffset.localPosition;
        //holdParent.localRotation = holdable.holdOffset.localRotation;
        //holdParent.localScale = holdable.holdOffset.localScale;

        //holdable.isHeld = true;
    }

    public void DropItem(bool drop)
    {
        if (currentHeldItem == null)
            return;

        currentHeldItem.transform.SetParent(null);
        if (drop)
        {
            currentHeldItem.DropItem(player, dropOrigin);
        }
        currentHeldItem.isHeld = false;
        currentHeldItem = null;
    }

    public void EquipItem(Holdable holdable)
    {
        if(currentHeldItem != null)
        {
            currentHeldItem.isHeld = false;
            currentHeldItem.gameObject.SetActive(false);
        }

        currentHeldItem = holdable;

        if(currentHeldItem != null)
        {
            currentHeldItem.isHeld = true;
            currentHeldItem.gameObject.SetActive(true);

            holdParent.localPosition = currentHeldItem.holdOffset.localPosition;
            holdParent.localRotation = currentHeldItem.holdOffset.localRotation;
            holdParent.localScale = currentHeldItem.holdOffset.localScale;
        }
    }

    public void LockInteraction(bool locked)
    {
        canInteract = !locked;
    }
}
