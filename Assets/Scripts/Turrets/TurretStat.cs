using System.Collections.Generic;
using UnityEngine;

public class TurretStat
{
    /// <summary>
    /// Calculates all the single contributions in the total stat output
    /// </summary>

    public TurretStatType statType;

    private List<ModuleStatContribution> contributions = new();

    private List<ModuleStatContribution> previewContributions = new();

    public TurretStat(TurretStatType statType)
    {
        this.statType = statType;
    }

    public void AddContribution(ModuleStatContribution statContribution)
    {
        contributions.Add(statContribution);
    }

    public void AddPreviewContribution(ModuleStatContribution statContribution)
    {
        previewContributions.Add(statContribution);
    }

    public int GetCurrentValue() => Mathf.RoundToInt(GetCurrentFloatValue());

    public float GetCurrentFloatValue()
    {
        float flatValue = 0;
        float valueModifier = 0;

        foreach (ModuleStatContribution contribution in contributions)
        {
            flatValue += contribution.GetCurrentFlatValue();
            valueModifier += contribution.GetCurrentValueModifier();
        }

        float result = flatValue;
        result *= 1f + valueModifier;

        return result;
    }

    public int GetCurrentPreviewValue() => Mathf.RoundToInt(GetCurrentPreviewFloatValue());

    public float GetCurrentPreviewFloatValue()
    {
        float flatValue = 0;
        float valueModifier = 0;

        foreach (ModuleStatContribution contribution in contributions)
        {
            flatValue += contribution.GetCurrentFlatValue();
            valueModifier += contribution.GetCurrentValueModifier();
        }

        foreach (ModuleStatContribution contribution in previewContributions)
        {
            flatValue += contribution.GetCurrentFlatValue();
            valueModifier += contribution.GetCurrentValueModifier();
        }

        float result = flatValue;
        result *= 1f + valueModifier;

        return result;
    }

    public void RemoveContributions(TurretModule turretModule)
    {
        contributions.RemoveAll(c => c.Source == turretModule);
        previewContributions.RemoveAll(c => c.Source == turretModule);
    }

    public void ClearPreviewContributions()
    {
        previewContributions.Clear();
    }
}