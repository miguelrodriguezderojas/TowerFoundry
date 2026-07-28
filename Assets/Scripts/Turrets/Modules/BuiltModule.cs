using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuiltModule : MonoBehaviour
{
    [SerializeField]
    private List<Anchorage> anchorages = new List<Anchorage>();

    [SerializeField]
    private ModuleDefinition definition;

    [SerializeField]
    private Transform meshParent;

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

    public Transform GetMeshParentTransform()
    {
        return meshParent;
    }

    public ModuleDefinition GetModuleDefinition()
    {
        return definition;
    }

    public int GetModuleWeight()
    {
        int weight = 0;

        WeightEffect weightEffect = (WeightEffect)definition.effects.Where(x => x is WeightEffect).FirstOrDefault();

        if (weightEffect != null)
            weight = weightEffect.GetModuleWeight();


        return weight;
    }
}
