using RainbowArt.CleanFlatUI;
using UnityEngine;
using UnityEngine.UI;

public class ModuleStatus : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI moduleName;
    [SerializeField] private TMPro.TextMeshProUGUI conditionText;
    [SerializeField] private Image conditionFill;
    [SerializeField]
    private ModuleSlot moduleSlot;

    [SerializeField]
    private Image icon;

    [SerializeField]
    private Sprite defaultSprite;

    [SerializeField]
    private ProgressBar wearBar;

    private BuiltModule currentModule;

    [SerializeField]
    private Button dismantleButton;

    private void Awake()
    {
        dismantleButton.onClick.AddListener(RemoveModule);
    }

    public void RemoveModule()
    {
        if (currentModule != null && currentModule.Instance.MountedTurret != null)
            currentModule.Instance.MountedTurret.RemoveModule(currentModule);
    }

    public void LoadStatus(BuiltModule builtModule)
    {
        currentModule = builtModule;
        if (moduleName != null) moduleName.text = builtModule != null ? builtModule.GetModuleDefinition().moduleName : moduleSlot + " / EMPTY";
        float condition = builtModule != null ? Mathf.Clamp(builtModule.GetModuleWear(), 0, 100) : 0;
        if (conditionText != null) conditionText.text = builtModule != null ? $"CONDITION  {condition:0}%" : "NO MODULE INSTALLED";
        if (conditionFill != null)
        {
            conditionFill.rectTransform.anchorMax = new Vector2(condition / 100f, 1);
            conditionFill.color = TurretInspectionView.ConditionColor(condition);
        }
        dismantleButton.interactable = builtModule != null;
        SetIconFromBuiltModule(builtModule);
        SetCurrentWear(builtModule);
    }

    private void SetIconFromBuiltModule(BuiltModule builtModule)
    {
        Sprite sprite = defaultSprite;

        if(builtModule!= null)
            sprite = builtModule.GetModuleDefinition().moduleIcon;

        icon.sprite = sprite;
    }

    public ModuleSlot GetModuleSlot()
    {
        return moduleSlot;
    }

    private void SetCurrentWear(BuiltModule builtModule)
    {
        float wear = 0;

        if(builtModule != null)
        {
            wear = builtModule.GetModuleWear();
        }

        wearBar.CurrentValue = wear;
    }
}
