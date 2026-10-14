using System.Collections.Generic;
using UnityEngine;

public class ItemPlacePreview : MonoBehaviour
{
    [SerializeField]
    private Material validMaterial;

    [SerializeField]
    private Material wrongMaterial;

    [SerializeField]
    private List<MeshRenderer>  meshRenderers;

    [HideInInspector]
    public bool placed = false;

    private Transform originalParent;

    [SerializeField]
    private GameObject meshParent;

    private void Awake()
    {
        originalParent = transform.parent;

        DisablePreview();
    }

    public void PlaceValidPreview(Transform transform)
    {
        PlacePreview(transform, validMaterial);
    }

    public void PlaceWrongPreview(Transform transform)
    {
        PlacePreview(transform, wrongMaterial);
    }

    private void PlacePreview(Transform transform, Material material)
    {
        foreach (MeshRenderer mr in meshRenderers)
        {
            mr.material = material;
        }

        this.transform.SetParent(transform, false);

        this.transform.localPosition = originalParent.localPosition;
        this.transform.localRotation = originalParent.localRotation;
        this.transform.localScale = Vector3.one;

        this.transform.SetParent(null, true);

        meshParent.SetActive(true);

        placed = true;
    }

    public void DisablePreview()
    {
        HidePreview();
        if (transform.parent != originalParent)
            transform.parent = originalParent;
    }

    // Safe during the owner's OnDisable: do not change the hierarchy here.
    public void HidePreview()
    {
        meshParent.SetActive(false);

        placed = false;
    }

    public void SetMeshParentPosition(Vector3 position)
    {
        meshParent.transform.localPosition = position;
    }
}

public struct PreviewData
{
    public Anchorage Anchorage;
    public ModuleValidationResult ValidationResult;
}
