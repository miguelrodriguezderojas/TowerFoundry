using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Coordinates the existing tab branches, auto-created cards and the validated layout.</summary>
public class TechTreeUI : MonoBehaviour
{
    [SerializeField] private WorkBenchUI workbench;
    [SerializeField] private TechTreeDefinition definition;
    [SerializeField] private ModuleCard cardPrefab;
    [SerializeField] private TechTreeBranchUI[] branches;
    [SerializeField] private TechTreeLayout.Settings layout = new();
    public IReadOnlyList<TechTreeBranchUI> Branches => branches;
    public TechTreeLayout.Settings Layout => layout;
    public string LastError { get; private set; }

    [ContextMenu("Rebuild technology tree")]
    private void RebuildFromInspector() => Rebuild();

    public bool Rebuild()
    {
        // The manager's asset is authoritative during play. The serialized asset supports editor preview.
        var source = Application.isPlaying && TechTreeManager.Instance != null ? TechTreeManager.Instance.Definition : definition;
        if (!TechTreeGraph.TryBuild(source != null ? source.Items : null, out var graph, out var error))
            return Fail(error);
        if (cardPrefab == null || branches == null || branches.Length == 0) return Fail("Missing card prefab or branch views.");
        var membership = new Dictionary<TechTreeItemDefinition, HashSet<TechTreeBranchUI>>();
        foreach (var item in graph.Order)
        {
            var selected = new HashSet<TechTreeBranchUI>(branches.Where(branch => branch.CategorySeeds.Contains(item)));
            if (selected.Count == 0)
            {
                foreach (var prerequisite in graph.Requirements[item])
                    selected.UnionWith(membership[prerequisite].Where(branch => branch.Slot == item.Module.ModuleType));
                if (selected.Count == 0)
                {
                    var fallback = branches.FirstOrDefault(branch => branch.Slot == item.Module.ModuleType);
                    if (fallback == null) return Fail("No branch configured for module slot " + item.Module.ModuleType + ".");
                    selected.Add(fallback);
                }
            }
            membership[item] = selected;
        }
        LastError = null;
        var cards = new List<ModuleCard>();
        foreach (var branch in branches)
        {
            var visible = graph.WithAncestors(graph.Order.Where(item => membership[item].Contains(branch)));
            cards.AddRange(branch.Build(graph, visible, cardPrefab, layout));
        }
        workbench.ReplaceModuleCards(cards);
        var preview = new TechTreeProgress();
        foreach (var item in graph.Order) if (item.DefaultUnlocked) preview.UnlockItem(item);
        foreach (var branch in branches) branch.Connections.RefreshStates(preview.GetState);
        if (Application.isPlaying) RefreshConnections();
        return true;
    }

    private bool Fail(string message)
    {
        LastError = message;
        if (branches != null) foreach (var branch in branches) if (branch != null) branch.ShowError(message);
        Debug.LogError("Workbench tech tree: " + message, this);
        return false;
    }

    public void RefreshConnections()
    {
        if (LastError != null || TechTreeManager.Instance == null || branches == null) return;
        foreach (var branch in branches) branch.Connections.RefreshStates(TechTreeManager.Instance.GetItemState);
    }
}
