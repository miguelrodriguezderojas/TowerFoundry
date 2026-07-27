using UnityEngine;

public class BuiltModule : MonoBehaviour
{
    private WorldModule worldModule;

    private ModuleType moduleType;

    [SerializeField]
    private Transform anchorage;

    public void SetWorldModule(WorldModule worldModule)
    {
        this.worldModule = worldModule;
    }

    public ModuleType GetModuleType()
    {
        return moduleType;
    }

    public void SetModuleType(ModuleType type)
    {
        moduleType = type;
    }

    public void ResetTransform()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    public Transform GetAnchorage()
    {
        return anchorage;
    }
}
