using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A branch lives inside an existing tab view. ModuleCard remains the node and action UI.</summary>
public class TechTreeBranchUI : MonoBehaviour
{
    [SerializeField] private ModuleType slot;
    [Tooltip("Existing category membership. New technologies inherit the category of their prerequisites.")]
    [SerializeField] private List<TechTreeItemDefinition> categorySeeds = new();
    [SerializeField] private ScrollRect scroll;
    [SerializeField] private RectTransform content;
    [SerializeField] private TechTreeConnectionUI connections;
    [SerializeField] private TextMeshProUGUI errorLabel;
    public ModuleType Slot => slot;
    public IReadOnlyList<TechTreeItemDefinition> CategorySeeds => categorySeeds;
    public RectTransform Content => content;
    public ScrollRect Scroll => scroll;
    public TechTreeConnectionUI Connections => connections;

    public void ShowError(string message)
    {
        if (errorLabel != null) { errorLabel.text = message == null ? "" : "TECH TREE ERROR\n" + message; errorLabel.gameObject.SetActive(message != null); }
        content.gameObject.SetActive(message == null);
    }

    public List<ModuleCard> Build(TechTreeGraph graph, HashSet<TechTreeItemDefinition> visible, ModuleCard prefab, TechTreeLayout.Settings settings)
    {
        ShowError(null);
        var nodes = new Dictionary<TechTreeItemDefinition, ModuleCard>();
        foreach (var card in content.GetComponentsInChildren<ModuleCard>(true))
        {
            if (card.moduleTechTreeDefinition != null && visible.Contains(card.moduleTechTreeDefinition) && !nodes.ContainsKey(card.moduleTechTreeDefinition))
                nodes.Add(card.moduleTechTreeDefinition, card);
            else Remove(card.gameObject);
        }
        foreach (var item in graph.Order.Where(visible.Contains))
        {
            if (!nodes.TryGetValue(item, out var card))
            {
#if UNITY_EDITOR
                card = !Application.isPlaying ? ((GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab.gameObject, content)).GetComponent<ModuleCard>() : Instantiate(prefab, content);
#else
                card = Instantiate(prefab, content);
#endif
                nodes.Add(item, card);
            }
            card.Bind(item);
            card.gameObject.name = item.name + "Node";
        }
        var layout = TechTreeLayout.Calculate(graph, visible, settings);
        content.anchorMin = content.anchorMax = new Vector2(0, 1);
        content.pivot = new Vector2(0, 1);
        content.sizeDelta = layout.Size;
        foreach (var item in nodes.Keys)
        {
            var rect = (RectTransform)nodes[item].transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.localScale = Vector3.one;
            rect.sizeDelta = new Vector2(Mathf.Max(100, settings.nodeSize.x), Mathf.Max(80, settings.nodeSize.y));
            rect.anchoredPosition = layout.Positions[item];
        }
        var edges = new List<TechTreeConnectionUI.Edge>();
        foreach (var item in graph.Order.Where(visible.Contains))
            foreach (var prerequisite in graph.Requirements[item])
                edges.Add(new TechTreeConnectionUI.Edge { from = (RectTransform)nodes[prerequisite].transform, to = (RectTransform)nodes[item].transform,
                    prerequisite = prerequisite, dependent = item, tierSpan = graph.Tiers[item] - graph.Tiers[prerequisite] });
        connections.SetEdges(edges);
        connections.transform.SetAsFirstSibling();
        UpdateHeadings(graph, visible, settings, prefab.GetComponentInChildren<TextMeshProUGUI>(true).font);
        scroll.horizontal = scroll.vertical = true;
        scroll.StopMovement();
        content.anchoredPosition = Vector2.zero;
        return graph.Order.Where(visible.Contains).Select(item => nodes[item]).ToList();
    }

    private void UpdateHeadings(TechTreeGraph graph, HashSet<TechTreeItemDefinition> visible, TechTreeLayout.Settings settings, TMP_FontAsset font)
    {
        var headings = content.Find("TierHeadings");
        if (headings == null) { headings = new GameObject("TierHeadings", typeof(RectTransform)).transform; headings.SetParent(content, false); }
        var rect = (RectTransform)headings;
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
        foreach (Transform child in headings.Cast<Transform>().ToArray()) Remove(child.gameObject);
        foreach (int tier in visible.Select(item => graph.Tiers[item]).Distinct().OrderBy(t => t))
        {
            var label = new GameObject("Tier" + tier, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.transform.SetParent(headings, false);
            label.font = font; label.text = "TIER " + tier.ToString("0") /*+ (tier == 0 ? "  /  BASIC SYSTEMS" : "  /  ADVANCED SYSTEMS")*/;
            label.fontSize = 14; label.color = new Color32(155, 177, 188, 255); label.raycastTarget = false;
            label.rectTransform.anchorMin = label.rectTransform.anchorMax = label.rectTransform.pivot = new Vector2(0, 1);
            label.rectTransform.anchoredPosition = new Vector2(settings.padding.x + tier * (Mathf.Max(100, settings.nodeSize.x) + Mathf.Max(40, settings.columnGap)), -4);
            label.rectTransform.sizeDelta = new Vector2(settings.nodeSize.x, 24);
        }
    }

    private static void Remove(GameObject value)
    {
        value.SetActive(false);
        if (Application.isPlaying)
        {
            // Exclude pending-destruction nodes from another rebuild in the same frame.
            value.transform.SetParent(null, false);
            Destroy(value);
        }
        else DestroyImmediate(value);
    }
}
