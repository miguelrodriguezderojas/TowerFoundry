using System.Collections.Generic;
using System.Linq;

/// <summary>Validated dependency graph. No scene objects or progression state are modified.</summary>
public sealed class TechTreeGraph
{
    public readonly List<TechTreeItemDefinition> Order = new();
    public readonly Dictionary<TechTreeItemDefinition, int> Tiers = new();
    public readonly Dictionary<TechTreeItemDefinition, TechTreeItemDefinition[]> Requirements = new();

    public static bool TryBuild(IReadOnlyList<TechTreeItemDefinition> items, out TechTreeGraph graph, out string error)
    {
        graph = new TechTreeGraph();
        error = null;
        if (items == null) { error = "TechTreeDefinition has no item list."; return false; }
        var known = new HashSet<TechTreeItemDefinition>();
        foreach (var item in items)
        {
            if (item == null) { error = "TechTreeDefinition contains a missing module reference."; return false; }
            if (!known.Add(item)) { error = "Duplicate technology: " + item.name; return false; }
            if (item.Module == null) { error = "Technology '" + item.name + "' has no ModuleDefinition."; return false; }
        }
        var remaining = new Dictionary<TechTreeItemDefinition, int>();
        var children = items.ToDictionary(item => item, item => new List<TechTreeItemDefinition>());
        foreach (var item in items)
        {
            var requirements = item.Prerequisites == null ? new TechTreeItemDefinition[0] : item.Prerequisites.Distinct().ToArray();
            foreach (var prerequisite in requirements)
            {
                if (prerequisite == null) { error = "Technology '" + item.name + "' has a missing prerequisite reference."; return false; }
                if (prerequisite == item) { error = "Self dependency: '" + item.name + "' requires itself."; return false; }
                if (!known.Contains(prerequisite)) { error = "Technology '" + item.name + "' requires '" + prerequisite.name + "', which is absent from TechTreeDefinition."; return false; }
                children[prerequisite].Add(item);
            }
            graph.Requirements[item] = requirements;
            remaining[item] = requirements.Length;
            graph.Tiers[item] = 0;
        }
        // Kahn's algorithm avoids recursive stack growth, including on invalid graphs.
        var ready = new Queue<TechTreeItemDefinition>(items.Where(item => remaining[item] == 0));
        while (ready.Count > 0)
        {
            var item = ready.Dequeue();
            graph.Order.Add(item);
            foreach (var child in children[item])
            {
                graph.Tiers[child] = System.Math.Max(graph.Tiers[child], graph.Tiers[item] + 1);
                if (--remaining[child] == 0) ready.Enqueue(child);
            }
        }
        if (graph.Order.Count == items.Count) return true;
        var path = new List<TechTreeItemDefinition>();
        var current = items.First(item => remaining[item] > 0);
        while (!path.Contains(current))
        {
            path.Add(current);
            current = graph.Requirements[current].First(item => remaining[item] > 0);
        }
        error = "Dependency cycle (requires): " + string.Join(" -> ", path.Skip(path.IndexOf(current)).Select(item => item.name).Concat(new[] { current.name }));
        return false;
    }

    public HashSet<TechTreeItemDefinition> WithAncestors(IEnumerable<TechTreeItemDefinition> items)
    {
        var result = new HashSet<TechTreeItemDefinition>();
        var pending = new Stack<TechTreeItemDefinition>(items);
        while (pending.Count > 0)
        {
            var item = pending.Pop();
            if (!result.Add(item)) continue;
            foreach (var prerequisite in Requirements[item]) pending.Push(prerequisite);
        }
        return result;
    }
}
