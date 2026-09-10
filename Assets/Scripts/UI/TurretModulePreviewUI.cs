using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Contextual, non-interactive card for the module currently evaluated by placement.</summary>
public class TurretModulePreviewUI : MonoBehaviour
{
    public TextMeshProUGUI moduleName, changes;
    public Image icon;
    public GameObject iconPlate;
    public CanvasGroup group;
    private Turret turret;
    private BuiltModule module;
    private TurretUI.ViewState state;
    private float fade;

    public void SetContext(Turret target, TurretUI.ViewState viewState)
    {
        bool changed = target != turret || (target != null && target.PreviewModule != module);
        turret = target;
        module = target != null ? target.PreviewModule : null;
        state = viewState;
        if (!HasContext()) { Hide(); return; }
        if (changed || !gameObject.activeSelf) fade = 0;
        moduleName.text = module.GetModuleDefinition().moduleName;
        icon.sprite = module.GetModuleDefinition().moduleIcon;
        iconPlate.SetActive(icon.sprite != null);
        changes.text = FormatChanges(turret.turretStats.GetPreviewChanges());
        int rows = 0;
        foreach (var change in turret.turretStats.GetPreviewChanges()) rows++;
        float bodyHeight = Mathf.Clamp(rows * 23, 30, 260);
        changes.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight);
        ((RectTransform)transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 116 + bodyHeight);
        group.interactable = group.blocksRaycasts = false;
        group.alpha = fade;
        gameObject.SetActive(true);
    }

    private bool HasContext() => state == TurretUI.ViewState.Preview && turret != null && module != null &&
        turret.PreviewModule == module && module.Instance != null && module.Instance.State == ModuleState.Equipped;

    private void Update()
    {
        // Also reject destroyed/unequipped objects if their final placement event cannot run.
        if (!HasContext()) { Hide(); return; }
        fade = Mathf.MoveTowards(fade, 1, Time.unscaledDeltaTime / .16f);
        group.alpha = fade;
    }

    private void Hide()
    {
        fade = 0;
        group.alpha = 0;
        group.interactable = group.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    public static string FormatChanges(IEnumerable<KeyValuePair<TurretStatType, int>> values)
    {
        var text = new StringBuilder();
        foreach (var change in values)
        {
            if (change.Value == 0) continue;
            if (text.Length > 0) text.AppendLine();
            string name = change.Key == TurretStatType.DoTDamage ? "DoT Damage" : change.Key == TurretStatType.DoTDuration ? "DoT Duration" :
                System.Text.RegularExpressions.Regex.Replace(change.Key.ToString(), "([a-z])([A-Z])", "$1 $2");
            text.Append(name).Append("<pos=200><color=").Append(change.Value > 0 ? "#61E0C2" : "#FF7068")
                .Append('>').Append(change.Value.ToString("+0;-0")).Append("</color>");
        }
        return text.Length == 0 ? "NO STAT CHANGES" : text.ToString();
    }
}
