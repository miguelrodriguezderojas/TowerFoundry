using UnityEngine;

public class Anchorage : MonoBehaviour
{
    public ModuleType fittingModule;

    [HideInInspector]
    public TurretModule installedModule;

    public bool Occupied => installedModule != null;
}
