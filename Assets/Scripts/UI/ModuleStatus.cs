using RainbowArt.CleanFlatUI;
using UnityEngine;
using UnityEngine.UI;

public class ModuleStatus : MonoBehaviour
{
    [SerializeField]
    private ModuleSlot moduleSlot;

    [SerializeField]
    private Image icon;

    [SerializeField]
    private Sprite defaultSprite;

    [SerializeField]
    private ProgressBar wearBar;

    public void LoadStatus(BuiltModule builtModule)
    {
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
