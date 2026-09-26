using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public abstract class Holdable : MonoBehaviour
{
    [SerializeField]
    private Sprite itemIcon;

    protected Rigidbody rb;

    public Transform holdOffset;

    [SerializeField]
    private LayerMask holdableMask;

    [SerializeField]
    private LayerMask defaultMask;

    [SerializeField]
    private GameObject meshParent;

    private List<GameObject> meshList = new List<GameObject>();

    [HideInInspector]
    public bool isHeld = false;

    [SerializeField]
    private Collider interactionCollider;

    [HideInInspector]
    public int inventorySlotIndex;

    [SerializeField]
    private HoldableType holdableType;

    public string InventoryName;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        RegisterMeshesRecursively(meshParent);

        SetMeshLayer(defaultMask);
    }

    public virtual void PickUpItem(Player player)
    {
        bool picked = PlayerInventory.Instance.TryPickUpItem(this);
        if (!picked)
            return;

        rb.isKinematic = true;
        rb.useGravity = false;
        ResetTransform();

        SetMeshLayer(holdableMask);

        if(interactionCollider != null)
        {
            interactionCollider.enabled = false;
        }
    }

    public virtual void DropItem(Player player, Transform dropOrigin)
    {
        rb.isKinematic = false;
        rb.useGravity = true;

        transform.position = dropOrigin.position;
        transform.rotation = dropOrigin.rotation;

        rb.AddForce(dropOrigin.forward * 3f, ForceMode.Impulse);

        SetMeshLayer(defaultMask);

        if (interactionCollider != null)
        {
            interactionCollider.enabled = true;
        }
    }

    public void StoreInInventory(Player player)
    {
        player.PickUpItem(this);
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        ResetTransform();
        SetMeshLayer(holdableMask);
        UnequipItem();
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

    void RegisterMeshesRecursively(GameObject obj)
    {
        if (obj == null)
            return;

        meshList.Add(obj);

        foreach (Transform child in obj.transform)
        {
            RegisterMeshesRecursively(child.gameObject);
        }
    }

    private void SetMeshLayer(LayerMask layer)
    {
        int layerIndex = Mathf.RoundToInt(Mathf.Log(layer.value, 2));

        foreach (GameObject go in meshList)
        {
            go.layer = layerIndex;
        }
    }

    public virtual Sprite GetItemSprite()
    {
        return itemIcon;
    }

    public virtual void UnequipItem()
    {
        isHeld = false;
        gameObject.SetActive(false);

        UnbindEvents();
    }

    public virtual void EquipItem()
    {
        isHeld = true;
        gameObject.SetActive(true);

        BindEvents();
    }

    public virtual void BindEvents()
    {

    }

    public virtual void UnbindEvents()
    {

    }

    public HoldableTypeData GetTypeData()
    {
        return HoldableTypeDatabase.GetData(holdableType);
    }
}

public enum HoldableType
{
    FPSWeapon,
    TurretModule
}