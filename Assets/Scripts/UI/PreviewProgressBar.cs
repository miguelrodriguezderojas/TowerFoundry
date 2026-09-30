using UnityEngine;
using RainbowArt.CleanFlatUI;


public class PreviewProgressBar : MonoBehaviour
{
    [SerializeField]
    private ProgressBar frontProgressBar;

    [SerializeField]
    private ProgressBar backProgressBar;

    [SerializeField]
    private GameObject frontBackgroundArea;

    public void SetValue(PreviewProgressBarValues values)
    {
        if(values.PreviewValue == values.CurrentValue && values.PreviewMaxValue == values.CurrentMaxValue)
        {
            SetSingleProgressBar(values);
            return;
        }

        float currentRatio = values.CurrentMaxValue > 0 ? (float)values.CurrentValue / (float)values.CurrentMaxValue : 0f;

        float previewRatio = values.PreviewMaxValue > 0 ? (float)values.PreviewValue / (float)values.PreviewMaxValue : 0f;

        if (currentRatio <= previewRatio)
        {
            SetFrontAsCurrent(values);
        }
        else
        {
            SetBackAsCurrent(values);
        }
    }

    private void SetSingleProgressBar(PreviewProgressBarValues values)
    {
        backProgressBar.gameObject.SetActive(false);
        frontBackgroundArea.SetActive(true);

        frontProgressBar.MaxValue = values.CurrentMaxValue == 0 ? 0.5f : values.CurrentMaxValue;
        frontProgressBar.CurrentValue = values.CurrentValue;
    }

    private void SetFrontAsCurrent(PreviewProgressBarValues values)
    {
        backProgressBar.gameObject.SetActive(true);
        frontBackgroundArea.SetActive(false);

        float maxValue = values.CurrentMaxValue >= values.PreviewMaxValue ? values.CurrentMaxValue : values.PreviewMaxValue;

        if (maxValue == 0)
            maxValue = 0.5f;

        frontProgressBar.MaxValue = maxValue;
        frontProgressBar.CurrentValue = values.CurrentValue;

        backProgressBar.MaxValue = maxValue;
        backProgressBar.CurrentValue = values.PreviewValue;
    }

    private void SetBackAsCurrent(PreviewProgressBarValues values)
    {
        backProgressBar.gameObject.SetActive(true);
        frontBackgroundArea.SetActive(false);

        float maxValue = values.CurrentMaxValue >= values.PreviewMaxValue ? values.CurrentMaxValue : values.PreviewMaxValue;

        if (maxValue == 0)
            maxValue = 0.5f;

        backProgressBar.MaxValue = maxValue;
        backProgressBar.CurrentValue = values.CurrentValue;

        frontProgressBar.MaxValue = maxValue;
        frontProgressBar.CurrentValue = values.PreviewValue;
    }

}

public struct PreviewProgressBarValues
{
    public int CurrentValue;

    public int PreviewValue;

    public int CurrentMaxValue;

    public int PreviewMaxValue;
}
