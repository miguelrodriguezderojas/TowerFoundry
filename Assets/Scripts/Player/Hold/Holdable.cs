using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public abstract class Holdable : MonoBehaviour
{
    protected Rigidbody rb;

    public Transform holdOffset;

    [HideInInspector]
    public bool isHeld = false;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void PickUpItem(Player player)
    {
        rb.isKinematic = true;
        rb.useGravity = false;
        player.HeldController.PickUpItem(this);
        ResetTransform();
    }

    public virtual void DropItem(Player player, Transform dropOrigin)
    {
        rb.isKinematic = false;
        rb.useGravity = true;

        transform.position = dropOrigin.position;
        transform.rotation = dropOrigin.rotation;

        rb.AddForce(dropOrigin.forward * 3f, ForceMode.Impulse);
    }

    public virtual void UseItem(Player player)
    {

    }

    public virtual void CancelUseItem(Player player)
    {

    }

    public virtual void AlternativeUseItem(Player player)
    {

    }

    public virtual void CancelAlternativeUseItem(Player player)
    {

    }

    protected virtual void ResetTransform()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }
}
