using System.Collections.Generic;
using UnityEngine;

public class BuiltModule : MonoBehaviour
{
    [SerializeField]
    private List<Anchorage> anchorages = new List<Anchorage>();

    [SerializeField]
    private ModuleDefinition definition;

    public ModuleType GetModuleType()
    {
        return definition.type;
    }

    public void ResetTransform()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    public List<Anchorage> GetAnchorages()
    {
        return anchorages;
    }
}
