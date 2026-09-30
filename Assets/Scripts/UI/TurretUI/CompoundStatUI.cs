using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class CompoundStatUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI currentFirstStat;

    [SerializeField]
    private TextMeshProUGUI modifierFirstStat;

    [SerializeField]
    private TextMeshProUGUI currentSecondStat;

    [SerializeField]
    private TextMeshProUGUI modifierSecondStat;

    [SerializeField]
    private PreviewProgressBar progressBar;

    public void LoadCompoundStatData(TurretStat firstStat, TurretStat secondStat)
    {
        LoadStat(firstStat, currentFirstStat, modifierFirstStat);
        LoadStat(secondStat, currentSecondStat, modifierSecondStat);

        LoadProgressBar(firstStat, secondStat);
    }

    private void LoadStat(TurretStat stat, TextMeshProUGUI currentStat, TextMeshProUGUI modifierStat)
    {
        int modifier = stat.GetCurrentPreviewValue() - stat.GetCurrentValue();

        string modifierString = "";

        if (modifier != 0)
        {
            string sign = modifier > 0 ? "+" : "-";
            modifierString += $" {sign} {Mathf.Abs(modifier)}";

            modifierStat.gameObject.SetActive(true);
        }
        else
        {
            modifierStat.gameObject.SetActive(false);
        }

        currentStat.text = stat.GetCurrentValue().ToString();
        modifierStat.text = modifierString;
    }

    private void LoadProgressBar(TurretStat firstStat, TurretStat secondStat)
    {
        int currentFirstStat = firstStat.GetCurrentValue();
        int previewFirstStat = firstStat.GetCurrentPreviewValue();

        int currentSecondStat = secondStat.GetCurrentValue();
        int previewSecondStat = secondStat.GetCurrentPreviewValue();

        PreviewProgressBarValues progressBarValues = new PreviewProgressBarValues
        {
            CurrentValue = currentFirstStat,
            CurrentMaxValue = currentSecondStat,
            PreviewValue = previewFirstStat,
            PreviewMaxValue = previewSecondStat
        };

        progressBar.SetValue(progressBarValues);
    }
}
