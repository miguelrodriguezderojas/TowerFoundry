using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public abstract class Holdable : MonoBehaviour
{
    /// <summary>
    /// Manages logic for items that can be pickedup
    /// </summary>

    [SerializeField]
    protected HoldableDefinition holdableDefinition;

    protected Rigidbody rb;

    public Transform holdOffset;

    protected int holdableLayer;

    protected int defaultLayer;

    [SerializeField]
    private GameObject meshParent;

    private List<GameObject> meshList = new List<GameObject>();

    [HideInInspector]
    public bool isHeld = false;

    [SerializeField]
    private Collider interactionCollider;

    [HideInInspector]
    public int inventorySlotIndex;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        RegisterMeshesRecursively(meshParent);

        holdableLayer = LayerMask.NameToLayer("Holdable");
        defaultLayer = LayerMask.NameToLayer("Default");

        SetMeshLayer(defaultLayer);
    }

    #region HOLD ACTIONS

    public virtual void PickUpItem(Player player)
    {
        bool picked = PlayerInventory.Instance.TryPickUpItem(this);
        if (!picked)
            return;

        rb.isKinematic = true;
        rb.useGravity = false;
        ResetTransform();

        SetMeshLayer(holdableLayer);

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

        SetMeshLayer(defaultLayer);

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
        SetMeshLayer(holdableLayer);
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

    #endregion

    #region DATA

    public Sprite GetItemSprite()
    {
        return holdableDefinition.HoldableSprite;
    }

    public HoldableTypeData GetTypeData()
    {
        return HoldableTypeDatabase.GetData(holdableDefinition.HoldableType);
    }

    public string GetItemName()
    {
        return holdableDefinition.HoldableName;
    }

    #endregion

    public virtual void ResetTransform()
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

    protected void SetMeshLayer(int layerIndex)
    {
        if (layerIndex < 0 || layerIndex > 31)
        {
            Debug.LogError($"Cannot assign invalid layer index {layerIndex} to holdable meshes.", this);
            return;
        }

        foreach (GameObject go in meshList)
        {
            go.layer = layerIndex;
        }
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


}

public enum HoldableType
{
    FPSWeapon,
    TurretModule
}
