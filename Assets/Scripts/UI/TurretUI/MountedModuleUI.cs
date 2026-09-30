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
    private System.Action<BuiltModule> removeModule;

    public void LoadModuleData(BuiltModule builtModule, System.Action<BuiltModule> removeModule)
    {
        this.builtModule = builtModule;
        this.removeModule = removeModule;

        removeButton.onClick.RemoveListener(RemoveModule);
        removeButton.onClick.AddListener(RemoveModule);
        removeButton.interactable = removeModule != null;

        moduleIcon.sprite = builtModule.GetModuleDefinition().moduleIcon;
        moduleName.text = builtModule.GetModuleDefinition().moduleName;
        conditionUI.LoadCondition(builtModule.Instance.CurrentWear);
    }

    private void RemoveModule()
    {
        if (builtModule == null || removeModule == null || !removeButton.interactable)
            return;

        removeButton.interactable = false;
        removeModule(builtModule);
    }

    private void OnDestroy()
    {
        if (removeButton != null)
            removeButton.onClick.RemoveListener(RemoveModule);
    }

    public BuiltModule GetCurrentBuiltModule()
    {
        return builtModule;
    }
}
