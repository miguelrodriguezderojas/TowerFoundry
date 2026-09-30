using TMPro;
using UnityEngine;

public class SimpleStatUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI statName;

    [SerializeField]
    private TextMeshProUGUI currentStat;

    [SerializeField]
    private TextMeshProUGUI modifierStat;

    public void LoadStatData(TurretStat stat)
    {
        statName.text = stat.statType.ToString();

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
}
