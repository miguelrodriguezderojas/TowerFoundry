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
    private TextMeshProUGUI validationMessage;
    private Vector2 changesPosition;

    private void EnsureValidationMessage()
    {
        if (validationMessage != null) return;
        changesPosition = changes.rectTransform.anchoredPosition;
        validationMessage = Instantiate(moduleName, transform);
        validationMessage.name = "ValidationMessage";
        validationMessage.fontSize = 16;
        validationMessage.enableAutoSizing = false;
        validationMessage.fontStyle = FontStyles.Normal;
        validationMessage.alignment = TextAlignmentOptions.TopLeft;
        validationMessage.textWrappingMode = TextWrappingModes.Normal;
        validationMessage.overflowMode = TextOverflowModes.Overflow;
        validationMessage.color = new Color32(255, 184, 89, 255);
        validationMessage.raycastTarget = false;
        var rect = validationMessage.rectTransform;
        rect.anchorMin = changes.rectTransform.anchorMin;
        rect.anchorMax = changes.rectTransform.anchorMax;
        rect.pivot = changes.rectTransform.pivot;
        rect.anchoredPosition = changesPosition;
        rect.sizeDelta = changes.rectTransform.sizeDelta;
    }

    private float UpdateValidationMessage()
    {
        EnsureValidationMessage();
        validationMessage.text = turret.GetModulePreviewValidationResult() switch
        {
            ModuleValidationResult.NotEnoughWeightCapacity => "Not enough weight capacity",
            ModuleValidationResult.NotEnoughAvailablePower => "Not enough available power",
            ModuleValidationResult.NoCompatibleAttachmentPoint => "No compatible attachment point",
            _ => string.Empty
        };
        bool hasMessage = validationMessage.text.Length > 0;
        validationMessage.gameObject.SetActive(hasMessage);
        float height = hasMessage ? validationMessage.preferredHeight : 0;
        validationMessage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        float offset = hasMessage ? height + 8 : 0;
        changes.rectTransform.anchoredPosition = changesPosition + Vector2.down * offset;
        return offset;
    }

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
        float headerOffset = UpdateValidationMessage();
        changes.text = FormatChanges(turret.turretStats.GetPreviewChanges());
        int rows = 0;
        foreach (var change in turret.turretStats.GetPreviewChanges()) rows++;
        float bodyHeight = Mathf.Clamp(rows * 23, 30, 260);
        changes.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight);
        ((RectTransform)transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 116 + headerOffset + bodyHeight);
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
