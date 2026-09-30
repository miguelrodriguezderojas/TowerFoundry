using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Presentation only: reads the turret's authoritative stats and capabilities.</summary>
public class TurretInspectionView : MonoBehaviour
{
    public RectTransform detail;
    public CanvasGroup detailGroup;
    public CanvasGroup previewGroup;
    public TextMeshProUGUI combat, damage, effects, condition, statistics, hint;
    public TextMeshProUGUI previewRepairCost;
    public Image conditionFill;
    public ScrollRect statisticsScroll;
    public Button closeButton;
    public ModulePreviewUI modulePreview;
    private Turret loadedTurret;
    private TurretUI.ViewState state;
    private float expansion;
    private bool inspecting;

    private void Awake() { if (closeButton != null) closeButton.onClick.AddListener(Close); }
    private void Close() { if (inspecting && Player.Instance != null) Player.Instance.CloseUI(); }

    public void SetState(TurretUI.ViewState state)
    {
        this.state = state;
        inspecting = state == TurretUI.ViewState.Inspect;
        //if (modulePreview != null) 
        //    modulePreview.SetContext(loadedTurret, state);
        if (loadedTurret != null) LoadCombat(loadedTurret.turretStats);
        previewGroup.blocksRaycasts = inspecting;
        detailGroup.interactable = detailGroup.blocksRaycasts = inspecting;
        hint.text = inspecting ? "INSPECTION ACTIVE  /  ESC TO RETURN" : "INTERACT  /  INSPECT & CONTROL";
        if (state == TurretUI.ViewState.Hidden)
        {
            expansion = 0;
            ApplyExpansion();
        }
        else if (inspecting) detail.gameObject.SetActive(true);
    }

    private void Update()
    {
        expansion = Mathf.MoveTowards(expansion, inspecting ? 1 : 0, Time.unscaledDeltaTime / .22f);
        ApplyExpansion();
        // Fit in canvas coordinates, including narrow and short aspect ratios.
        var parent = transform.parent as RectTransform;
        if (parent != null)
        {
            float scale = Mathf.Min(1, (parent.rect.width - 40) / 1040f, (parent.rect.height - 40) / 680f);
            transform.localScale = Vector3.one * Mathf.Max(.1f, scale);
        }
    }

    private void ApplyExpansion()
    {
        float eased = expansion * expansion * (3 - 2 * expansion);
        detail.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 704 * eased);
        detailGroup.alpha = eased;
        detail.gameObject.SetActive(expansion > 0 || inspecting);
    }

    public static Color ConditionColor(float value) => value <= 25 ? new Color32(255, 112, 104, 255) :
        value <= 60 ? new Color32(255, 184, 89, 255) : new Color32(97, 224, 194, 255);

    public void Load(Turret turret)
    {
        loadedTurret = turret;

        //if (modulePreview != null) 
        //    modulePreview.SetContext(turret, state);

        var stats = turret.turretStats;

        var types = new HashSet<HitTypeType>(turret.CombatCapabilities.HitTypes.Select(t => t.Type));

        var applied = new HashSet<HitEffectType>(turret.CombatCapabilities.HitEffects.Select(e => e.Type));

        LoadCombat(stats);

        damage.text = types.Count == 0 ? "NO DAMAGE SYSTEM" : string.Join("   /   ", types.Select(t => t.ToString().ToUpperInvariant()));

        effects.text = applied.Count == 0 ? "NO ADDITIONAL EFFECTS" : string.Join("   /   ", applied);

        float value = Mathf.Clamp(turret.GetCurrentCondition(), 0, 100);

        condition.text = $"CONDITION  {value:0}%";

        conditionFill.rectTransform.anchorMax = new Vector2(value / 100, 1);

        conditionFill.color = ConditionColor(value);

        if (previewRepairCost != null) 
            previewRepairCost.text = turret.GetTotalRepairCost().ToString();

        statistics.text = FormatStatistics(stats, types, applied);

        statistics.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, statistics.preferredHeight + 16);
    }

    private void LoadCombat(TurretStats stats)
    {
        string range = inspecting ? Value(stats, TurretStatType.Range) : stats.GetStatOfType(TurretStatType.Range).GetCurrentValue().ToString();
        string rate = inspecting ? Value(stats, TurretStatType.ShotsPerMinute) : stats.GetStatOfType(TurretStatType.ShotsPerMinute).GetCurrentValue().ToString();
        combat.text = $"<size=30>{range}</size>  RANGE\n<size=30>{rate}</size>  SHOTS / MIN";
    }

    public static string FormatStatistics(TurretStats stats, HashSet<HitTypeType> types, HashSet<HitEffectType> effects)
    {
        var text = new StringBuilder();
        Add(text, stats, "01 / STRUCTURE", TurretStatType.Weight, TurretStatType.MaxWeight, TurretStatType.PowerGeneration, TurretStatType.PowerConsumption);
        Add(text, stats, "02 / TARGETING", TurretStatType.Range, TurretStatType.RotationAngle, TurretStatType.RotationSpeed, TurretStatType.Precision, TurretStatType.MaxDeviationAngle);
        Add(text, stats, "03 / WEAPON", TurretStatType.ShotsPerMinute, TurretStatType.ProjectileSpeed, TurretStatType.ProjectilePiercings);
        if (types.Contains(HitTypeType.Direct)) Add(text, stats, "04 / DIRECT DAMAGE", TurretStatType.DirectDamage);
        if (types.Contains(HitTypeType.Explosive)) Add(text, stats, "04 / EXPLOSIVE DAMAGE", TurretStatType.ExplosionDamage, TurretStatType.ExplosionRadius);
        if (effects.Contains(HitEffectType.DoT)) Add(text, stats, "05 / DAMAGE OVER TIME", TurretStatType.DoTDamage, TurretStatType.DoTDuration);
        if (effects.Contains(HitEffectType.Slow)) Add(text, stats, "05 / SLOW", TurretStatType.SlowAmount, TurretStatType.SlowDuration);
        if (effects.Contains(HitEffectType.Stun)) Add(text, stats, "05 / STUN", TurretStatType.StunDuration);
        return text.ToString();
    }

    private static void Add(StringBuilder text, TurretStats stats, string category, params TurretStatType[] fields)
    {
        if (text.Length > 0) text.AppendLine();
        text.Append("<color=#61E0C2><size=15>").Append(category).AppendLine("</size></color>");
        foreach (var field in fields)
        {
            string label = field == TurretStatType.DoTDamage ? "DoT Damage" : field == TurretStatType.DoTDuration ? "DoT Duration" :
                System.Text.RegularExpressions.Regex.Replace(field.ToString(), "([a-z])([A-Z])", "$1 $2");
            text.Append(label).Append("<pos=235>").Append(Value(stats, field)).AppendLine();
        }
    }

    private static string Value(TurretStats stats, TurretStatType field)
    {
        var stat = stats.GetStatOfType(field);
        int current = stat.GetCurrentValue(), delta = stat.GetCurrentPreviewValue() - current;
        return delta == 0 ? current.ToString() : $"{current} <color=#FFB859>({delta:+0;-0})</color>";
    }
}
