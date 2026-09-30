using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MountedModuleUI : MonoBehaviour
{
    [SerializeField]
    private Image moduleIcon;

    [SerializeField]
    private TextMeshProUGUI moduleName;

    [SerializeField]
    private ConditionUI conditionUI;

    [SerializeField]
    private Button removeButton;

    private BuiltModule builtModule;

    public void LoadModuleData(BuiltModule builtModule)
    {
        this.builtModule = builtModule;

        moduleIcon.sprite = builtModule.GetModuleDefinition().moduleIcon;
        moduleName.text = builtModule.GetModuleDefinition().moduleName;
        conditionUI.LoadCondition(builtModule.Instance.CurrentWear);
    }

    public BuiltModule GetCurrentBuiltModule()
    {
        return builtModule;
    }
}
