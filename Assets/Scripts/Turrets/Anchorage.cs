using UnityEngine;

public class Anchorage : MonoBehaviour
{
    public ModuleSlot fittingModule;

    public BuiltModule installedModule;

    public bool Occupied => installedModule != null;
}
