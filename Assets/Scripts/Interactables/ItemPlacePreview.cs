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
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Vector3 originalLocalScale;
    private Vector3 placementPosition;
    private Quaternion placementRotation;
    private Vector3 placementScale;

    [SerializeField]
    private GameObject meshParent;

    private void Awake()
    {
        originalParent = transform.parent;
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;
        originalLocalScale = transform.localScale;

        // Capture the authored pose relative to the module, excluding external parents
        // such as the player's scaled hold transform or a turret anchorage.
        Holdable owner = GetComponentInParent<Holdable>();
        Transform root = owner != null ? owner.transform : originalParent;
        Matrix4x4 pose = Matrix4x4.identity;
        for (Transform current = transform; current != null && current != root; current = current.parent)
        {
            pose = Matrix4x4.TRS(current.localPosition, current.localRotation, current.localScale) * pose;
        }
        if (root != null)
            pose = Matrix4x4.Scale(root.localScale) * pose;

        placementPosition = pose.MultiplyPoint3x4(Vector3.zero);
        placementRotation = pose.rotation;
        placementScale = pose.lossyScale;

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

    private void PlacePreview(Transform anchorage, Material material)
    {
        foreach (MeshRenderer mr in meshRenderers)
        {
            mr.material = material;
        }

        transform.SetParent(null, false);
        transform.SetPositionAndRotation(
            anchorage.position + anchorage.rotation * placementPosition,
            anchorage.rotation * placementRotation);
        transform.localScale = placementScale;

        meshParent.SetActive(true);

        placed = true;
    }

    public void DisablePreview()
    {
        HidePreview();
        if (transform.parent != originalParent)
            transform.SetParent(originalParent, false);
        transform.localPosition = originalLocalPosition;
        transform.localRotation = originalLocalRotation;
        transform.localScale = originalLocalScale;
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
