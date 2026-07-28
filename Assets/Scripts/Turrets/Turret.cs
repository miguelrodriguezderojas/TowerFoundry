using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField]
    private Anchorage foundationAnchorage;

    private List<BuiltModule> builtModules = new List<BuiltModule>();

    private List<Anchorage> turretAnchorages = new List<Anchorage>();

    public TurretStats stats = new TurretStats();

    private void Awake()
    {
        turretAnchorages.Add(foundationAnchorage);
    }

    public bool AcceptsModule(BuiltModule builtModule)
    {
        if (!AcceptsModuleOfType(builtModule.GetModuleDefinition().type))
            return false;

        if (!AcceptsModuleWeight(builtModule.GetModuleWeight()))
            return false;

        return true;
    }

    private bool AcceptsModuleOfType(ModuleType moduleType)
    {
        return turretAnchorages.Where(x => x.fittingModule == moduleType && !x.occupied).Any();
    }

    public bool AcceptsModuleWeight(int weight)
    {
        return stats.CurrentWeight + weight <= stats.MaxWeight;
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

        ApplyModuleEffects(builtModule);

        anchorage.occupied = true;
    }

    public Anchorage GetAnchorageForModuleType(ModuleType type)
    {
        return turretAnchorages.Where(x => x.fittingModule == type && !x.occupied).FirstOrDefault();
    }

    private void ApplyModuleEffects(BuiltModule builtModule)
    {
        foreach (ModuleEffect effect in builtModule.GetModuleDefinition().effects)
        {
            effect.Apply(this);
        }
    }
}
