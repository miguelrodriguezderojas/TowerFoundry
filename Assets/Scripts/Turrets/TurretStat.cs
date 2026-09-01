using System.Collections.Generic;
using UnityEngine;

public class TurretStat
{
    public TurretStatType statType;

    private List<StatContribution> contributions = new();

    private List<StatContribution> previewContributions = new();

    public TurretStat(TurretStatType statType)
    {
        this.statType = statType;
    }

    public void AddContribution(StatContribution statContribution)
    {
        contributions.Add(statContribution);
    }

    public void AddPreviewContribution(StatContribution statContribution)
    {
        previewContributions.Add(statContribution);
    }

    public int GetCurrentValue()
    {
        float flatValue = 0;
        float valueModifier = 0;

        foreach (StatContribution contribution in contributions)
        {
            flatValue += contribution.GetCurrentFlatValue();
            valueModifier += contribution.GetCurrentValueModifier();
        }

        float result = flatValue;
        result *= 1f + valueModifier;

        return Mathf.RoundToInt(result);
    }

    public int GetCurrentPreviewValue()
    {
        float flatValue = 0;
        float valueModifier = 0;

        foreach (StatContribution contribution in contributions)
        {
            flatValue += contribution.GetCurrentFlatValue();
            valueModifier += contribution.GetCurrentValueModifier();
        }

        foreach (StatContribution contribution in previewContributions)
        {
            flatValue += contribution.GetCurrentFlatValue();
            valueModifier += contribution.GetCurrentValueModifier();
        }

        float result = flatValue;
        result *= 1f + valueModifier;

        return Mathf.RoundToInt(result);
    }

    public void ClearPreviewContributions()
    {
        previewContributions.Clear();
    }
}