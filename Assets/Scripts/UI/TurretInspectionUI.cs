using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class TurretInspectionUI : MonoBehaviour
{
    [SerializeField]
    private Image moduleIcon;

    [SerializeField]
    private TextMeshProUGUI moduleName;

    [SerializeField]
    private List<StatsContainerUI> statsContainers = new List<StatsContainerUI>();

    [SerializeField]
    private ModuleCompatibilityUI compatibilityUI;

    [SerializeField]
    private MountedModulesUI mountedModulesUI;

    public void LoadData(Turret turret)
    {
        LoadHeader(turret);

        LoadStatsContainers(turret.turretStats);

        LoadCompatibility(turret);

        LoadMountedModules(turret);
    }

    private void LoadHeader(Turret turret)
    {
        if(turret.PreviewModule != null)
        {
            ModuleDefinition moduleDefinition = turret.PreviewModule.ModuleDefinition;

            LoadModuleData(moduleDefinition.HoldableSprite, moduleDefinition.HoldableName);
        }
        else
        {
            LoadStandardHeader();
        }
    }

    private void LoadStandardHeader()
    {
        moduleIcon.gameObject.SetActive(false);
        moduleName.text = "Turret Stats";
    }

    private void LoadModuleData(Sprite moduleIcon, string moduleName)
    {
        this.moduleIcon.sprite = moduleIcon;
        this.moduleName.text = moduleName;

        this.moduleIcon.gameObject.SetActive(true);
    }

    private void LoadStatsContainers(TurretStats turretStats)
    {
        foreach(StatsContainerUI statsContainer in statsContainers)
        {
            statsContainer.LoadContainerStats(turretStats);
        }
    }

    private void LoadCompatibility(Turret turret)
    {
        if(turret.PreviewModule == null)
        {
            compatibilityUI.gameObject.SetActive(false);
        }
        else
        {
            compatibilityUI.LoadCompatibilityData(turret.GetModulePreviewValidationResult());
            compatibilityUI.gameObject.SetActive(true);
        }
    }

    private void LoadMountedModules(Turret turret)
    {
        mountedModulesUI.LoadMountedModules(turret.GetTurretModules(), turret.RemoveModule);
    }
}
