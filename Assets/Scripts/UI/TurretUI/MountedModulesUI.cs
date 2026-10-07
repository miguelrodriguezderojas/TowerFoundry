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

    private List<MountedModuleUI> mountedModuleList = new List<MountedModuleUI>();

    public void LoadMountedModules(List<TurretModule> turretModules, System.Action<TurretModule> removeModule)
    {
        GameObjectUtilities.DestroyAllChildren(mountedModulesParent);
        mountedModuleList.Clear();

        bool firstSkip = false;

        foreach(TurretModule module in turretModules)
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
            mountedModuleUI.LoadModuleData(module, removeModule);
            mountedModuleList.Add(mountedModuleUI);
        }
    }
}
