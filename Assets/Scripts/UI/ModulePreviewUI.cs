using ProjectZima.PolygonModularTurretsPack;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModulePreviewUI : MonoBehaviour
{
    [SerializeField]
    private Image moduleIcon;

    [SerializeField]
    private TextMeshProUGUI moduleName;

    [SerializeField]
    private Transform statsParent;

    [SerializeField]
    private SimpleStatUI simpleStatPrefab;

    [SerializeField]
    private ModuleCompatibilityUI compatibilityUI;

    public void LoadData(Turret turret)
    {
        if (turret.PreviewModule == null)
            return;

        LoadModuleData(turret.PreviewModule.GetModuleDefinition().moduleIcon, turret.PreviewModule.GetModuleDefinition().moduleName);

        LoadStatsContribution(turret.PreviewModule.GetModuleDefinition().statsContributions, turret.turretStats);

        LoadCompatibility(turret.GetModulePreviewValidationResult());
    }

    private void LoadModuleData(Sprite moduleIcon, string moduleName)
    {
        this.moduleIcon.sprite = moduleIcon;
        this.moduleName.text = moduleName;
    }

    private void LoadStatsContribution(List<StatContribution> statContributions, TurretStats turretStats)
    {
        GameObjectUtilities.DestroyAllChildren(statsParent);

        foreach(StatContribution statContribution in statContributions)
        {
            TurretStat turretStat = turretStats.GetStatOfType(statContribution.statType);

            if (turretStat == null)
                return;

            if (turretStat.GetCurrentValue() == 0 && turretStat.GetCurrentPreviewValue() == 0)
                return;

            SimpleStatUI statUI = Instantiate(simpleStatPrefab, statsParent);

            statUI.LoadStatData(turretStat);
        }
    }

    private void LoadCompatibility(ModuleValidationResult validationResult)
    {
        compatibilityUI.LoadCompatibilityData(validationResult);
    }
}
