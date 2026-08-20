using UnityEngine;

public class TurretStat
{
    public int flatValue;

    public float valueModifier;

    public int previewFlatValue;

    public float previewValueModifier;

    public int GetCurrentValue()
    {
        float result = flatValue;
        result *= 1f + valueModifier;

        return Mathf.RoundToInt(result);
    }

    public int GetPreviewValue()
    {
        float result = flatValue + previewFlatValue;

        float modifier = valueModifier + previewValueModifier;

        result *= 1f + modifier;

        return Mathf.RoundToInt(result);
    }

    public void ResetStat()
    {
        flatValue = 0;
        valueModifier = 0;
    }

    public void ResetPreview()
    {
        previewFlatValue = 0;
        previewValueModifier = 0;
    }
}
