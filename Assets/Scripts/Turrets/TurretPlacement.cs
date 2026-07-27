using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretPlacement : MonoBehaviour
{
    [SerializeField]
    private Transform foundationAnchorage;

    private List<BuiltModule> builtModules = new List<BuiltModule>();

    public bool AcceptsModuleOfType(ModuleType moduleType)
    {
        bool accepted = false;

        switch (moduleType)
        {
            case ModuleType.Foundation:
                if (builtModules.Count == 0)
                    accepted = true;
                break;

            case ModuleType.Base:
                BuiltModule foundation = GetBuiltModuleOfType(ModuleType.Foundation);
                BuiltModule baseModule = GetBuiltModuleOfType(ModuleType.Base);

                if (foundation != null && baseModule == null)
                    accepted = true;
                break;

            case ModuleType.Weapon:
                BuiltModule baseModule_a = GetBuiltModuleOfType(ModuleType.Base);
                BuiltModule weapon = GetBuiltModuleOfType(ModuleType.Weapon);

                if (baseModule_a != null && weapon == null)
                    accepted = true;
                break;
        }

        return accepted;
    }

    public void PlaceModule(BuiltModule builtModule)
    {
        Transform anchorage = GetAnchorage(builtModule.GetModuleType());
        
        if (anchorage == null)
            return;

        builtModule.gameObject.SetActive(true);
        builtModule.transform.parent = anchorage;
        builtModule.ResetTransform();

        builtModules.Add(builtModule);
    }

    private Transform GetAnchorage(ModuleType type)
    {
        Transform anchorage = null;

        switch (type)
        {
            case ModuleType.Foundation:
                anchorage = foundationAnchorage;
                break;

            case ModuleType.Base:
                BuiltModule foundation = GetBuiltModuleOfType(ModuleType.Foundation);
                anchorage = foundation.GetAnchorage();
                break;

            case ModuleType.Weapon:
                BuiltModule baseModule = GetBuiltModuleOfType(ModuleType.Base);
                anchorage = baseModule.GetAnchorage();
                break;
        }

        return anchorage;
    }

    private BuiltModule GetBuiltModuleOfType(ModuleType moduleType)
    {
        BuiltModule module = builtModules.Where(x => x.GetModuleType() == moduleType).FirstOrDefault();

        return module;
    }
}
