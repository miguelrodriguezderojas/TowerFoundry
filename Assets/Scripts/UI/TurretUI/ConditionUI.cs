using RainbowArt.CleanFlatUI;
using TMPro;
using UnityEngine;

public class ConditionUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI conditionText;

    [SerializeField]
    private ProgressBar progressBar;

    public void LoadCondition(float condition)
    {
        string conditionString = $"{Mathf.RoundToInt(condition)}%";
        conditionText.text = conditionString;
        progressBar.CurrentValue = condition;
        progressBar.MaxValue = 100f;
    }
}
