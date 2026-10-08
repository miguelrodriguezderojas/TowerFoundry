using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class TurretStats
{
    /// <summary>
    /// Contains all turret different stats that sets the whole turret
    /// </summary>

    private List<TurretStat> turretStats = new List<TurretStat>();

    public TurretStats()
    {
        InitializeStats();
    }

    private void InitializeStats()
    {
        foreach(TurretStatType statType in System.Enum.GetValues(typeof(TurretStatType)))
        {
            TurretStat turretStat = new TurretStat(statType);
            turretStats.Add(turretStat);
        }
    }

    public void AddContribution(StatContribution statContribution, TurretModule module)
    {
        TurretStat turretStat = GetStatOfType(statContribution.statType);

        turretStat.AddContribution(new ModuleStatContribution(statContribution, module));
    }

    public void AddPreviewContribution(StatContribution statContribution, TurretModule module)
    {
        TurretStat turretStat = GetStatOfType(statContribution.statType);

        turretStat.AddPreviewContribution(new ModuleStatContribution(statContribution, module));
    }

    public TurretStat GetStatOfType(TurretStatType statType)
    {
        TurretStat turretStat = turretStats.FirstOrDefault(x => x.statType == statType);

        return turretStat;
    }

    public void RemoveModule(TurretModule turretModule)
    {
        foreach (var stat in turretStats) stat.RemoveContributions(turretModule);
    }

    public void ResetPreviews()
    {
        foreach(TurretStat stat in turretStats)
        {
            stat.ClearPreviewContributions();
        }
    }

    // Compare the existing calculated values; do not apply contributions a second time.
    public IEnumerable<KeyValuePair<TurretStatType, int>> GetPreviewChanges()
    {
        foreach (var stat in turretStats)
        {
            int delta = stat.GetCurrentPreviewValue() - stat.GetCurrentValue();
            if (delta != 0) yield return new KeyValuePair<TurretStatType, int>(stat.statType, delta);
        }
    }
}
