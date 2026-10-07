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

    private TurretModule turretModule;
    private System.Action<TurretModule> removeModule;

    public void LoadModuleData(TurretModule turretModule, System.Action<TurretModule> removeModule)
    {
        this.turretModule = turretModule;
        this.removeModule = removeModule;

        removeButton.onClick.RemoveListener(RemoveModule);
        removeButton.onClick.AddListener(RemoveModule);
        removeButton.interactable = removeModule != null;

        moduleIcon.sprite = turretModule.ModuleDefinition.HoldableSprite;
        moduleName.text = turretModule.ModuleDefinition.HoldableName;
        conditionUI.LoadCondition(turretModule.GetModuleWear());
    }

    private void RemoveModule()
    {
        if (turretModule == null || removeModule == null || !removeButton.interactable)
            return;

        removeButton.interactable = false;
        removeModule(turretModule);
    }

    private void OnDestroy()
    {
        if (removeButton != null)
            removeButton.onClick.RemoveListener(RemoveModule);
    }

    public TurretModule GetCurrentBuiltModule()
    {
        return turretModule;
    }
}
