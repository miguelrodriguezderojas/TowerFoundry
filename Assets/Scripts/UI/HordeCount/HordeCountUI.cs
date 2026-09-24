using TMPro;
using UnityEngine;

public class HordeCountUI : CoordinatedUI
{
    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool IsHUD => true;

    [SerializeField]
    private TextMeshProUGUI currentHordeText;

    private void Start()
    {
        HordeManager.Instance.OnNewHorde += LoadHordeCount;

        currentHordeText.text = (HordeManager.Instance.CurrentHordeIndex + 1).ToString();
    }

    private void LoadHordeCount(HordeDefinition definition, int index)
    {
        currentHordeText.text = (index + 1).ToString();
    }
}
