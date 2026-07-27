using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField]
    private Anchorage foundationAnchorage;

    private List<BuiltModule> builtModules = new List<BuiltModule>();

    private List<Anchorage> turretAnchorages = new List<Anchorage>();

    public TurretStats stats;

    private void Awake()
    {
        turretAnchorages.Add(foundationAnchorage);
    }

    public bool AcceptsModuleOfType(ModuleType moduleType)
    {
        return turretAnchorages.Where(x => x.fittingModule == moduleType && !x.occupied).Any();
    }

    public void PlaceModule(BuiltModule builtModule)
    {
        Anchorage anchorage = GetAnchorageForModuleType(builtModule.GetModuleType());
        
        if (anchorage == null)
            return;

        builtModule = Instantiate(builtModule);
        builtModule.gameObject.SetActive(true);
        builtModule.transform.parent = anchorage.transform;
        builtModule.ResetTransform();

        builtModules.Add(builtModule);

        turretAnchorages.AddRange(builtModule.GetAnchorages());

        anchorage.occupied = true;
    }

    private Anchorage GetAnchorageForModuleType(ModuleType type)
    {
        return turretAnchorages.Where(x => x.fittingModule == type && !x.occupied).FirstOrDefault();
    }
}
