using System.Collections.Generic;
using UnityEngine;

public class MountedModulesUI : MonoBehaviour
{
    [SerializeField]
    private MountedModuleUI mountedModulePrefab;

    [SerializeField]
    private Transform mountedModulesParent;

    [SerializeField]
    private GameObject horizontalDivider;

    public void LoadMountedModules(List<BuiltModule> builtModules)
    {
        GameObjectUtilities.DestroyAllChildren(mountedModulesParent);

        bool firstSkip = false;

        foreach(BuiltModule module in builtModules)
        {
            if (!firstSkip)
            {
                firstSkip = true;
            }
            else
            {
                Instantiate(horizontalDivider, mountedModulesParent);
            }

            MountedModuleUI mountedModuleUI = Instantiate(mountedModulePrefab, mountedModulesParent);
            mountedModuleUI.LoadModuleData(module);

            
        }
    }
}
