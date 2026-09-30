using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MountPointUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI mountPointName;

    [SerializeField]
    private Image selectedIcon;

    private ModuleSlot modulePointType;

    private void Awake()
    {
        SetEnabledIcon(false);
    }

    public void LoadMountPoint(ModuleSlot moduleSlot)
    {
        modulePointType = moduleSlot;

        mountPointName.text = $"• {moduleSlot.ToString()}";
    }

    public ModuleSlot GetMountPointType()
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
