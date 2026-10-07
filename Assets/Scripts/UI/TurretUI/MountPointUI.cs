using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MountPointUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI mountPointName;

    [SerializeField]
    private Image selectedIcon;

    private ModuleType modulePointType;

    private void Awake()
    {
        SetEnabledIcon(false);
    }

    public void LoadMountPoint(ModuleType moduleSlot)
    {
        modulePointType = moduleSlot;

        mountPointName.text = $"• {moduleSlot.ToString()}";
    }

    public ModuleType GetMountPointType()
    {
        return modulePointType;
    }

    private void SetEnabledIcon(bool enabled)
    {
        selectedIcon.gameObject.SetActive(enabled);
    }

    public void SelectMountPoint()
    {
        mountPointName.color = UIColors.Accent;

        SetEnabledIcon(true);
    }

    public void UnselectMountPoint()
    {
        mountPointName.color = UIColors.Primary;

        SetEnabledIcon(false);
    }
}
