using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretStats
{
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

    public void AddContribution(StatContribution statContribution, BuiltModule module)
    {
        statContribution.source = module;

        TurretStat turretStat = GetStatOfType(statContribution.statType);

        turretStat.AddContribution(statContribution);
    }

    public void AddPreviewContribution(StatContribution statContribution, BuiltModule module)
    {
        statContribution.source = module;

        TurretStat turretStat = GetStatOfType(statContribution.statType);

        turretStat.AddPreviewContribution(statContribution);
    }

    public TurretStat GetStatOfType(TurretStatType statType)
    {
        TurretStat turretStat = turretStats.FirstOrDefault(x => x.statType == statType);

        return turretStat;
    }

    public void ResetPreviews()
    {
        foreach(TurretStat stat in turretStats)
        {
            stat.ClearPreviewContributions();
        }
    }
}