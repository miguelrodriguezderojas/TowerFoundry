using System.Collections.Generic;
using UnityEngine;

public class StatsContainerUI : MonoBehaviour
{
    [SerializeField]
    private List<TurretStatType> containerStats = new List<TurretStatType>();

    [SerializeField]
    private SimpleStatUI simpleStatPrefab;

    [SerializeField]
    private Transform statsParent;

    public void LoadContainerStats(TurretStats turretStats)
    {
        GameObjectUtilities.DestroyAllChildren(statsParent);

        foreach(TurretStatType statType in containerStats)
        {
            TurretStat turretStat = turretStats.GetStatOfType(statType);

            if (turretStat == null)
                continue;

            if (turretStat.GetCurrentValue() == 0 && turretStat.GetCurrentPreviewValue() == 0)
                continue;

            SimpleStatUI statUI = Instantiate(simpleStatPrefab, statsParent);
            statUI.LoadStatData(turretStat);
        }
    }
}
