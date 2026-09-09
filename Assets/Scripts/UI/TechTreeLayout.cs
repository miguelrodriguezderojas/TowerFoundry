using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Pure tier layout in top-left UI coordinates; no GameObject manipulation.</summary>
public static class TechTreeLayout
{
    [Serializable]
    public class Settings
    {
        public Vector2 nodeSize = new Vector2(580, 120);
        [Min(40)] public float columnGap = 144;
        [Min(0)] public float rowGap = 18;
        public Vector2 padding = new Vector2(24, 16);
        [Min(24)] public float headingHeight = 24;
    }

    public sealed class Result
    {
        public readonly Dictionary<TechTreeItemDefinition, Vector2> Positions = new();
        public Vector2 Size;
        public float HeaderHeight;
    }

    public static Result Calculate(TechTreeGraph graph, HashSet<TechTreeItemDefinition> visible, Settings settings)
    {
        var result = new Result();
        if (visible.Count == 0) return result;
        var columns = graph.Order.Where(visible.Contains).GroupBy(item => graph.Tiers[item]).OrderBy(group => group.Key).ToArray();
        var size = new Vector2(Mathf.Max(100, settings.nodeSize.x), Mathf.Max(80, settings.nodeSize.y));
        float rowGap = Mathf.Max(0, settings.rowGap);
        float columnGap = Mathf.Max(40, settings.columnGap);
        int skipEdges = visible.Sum(item => graph.Requirements[item].Count(p => graph.Tiers[item] - graph.Tiers[p] > 1));
        // Long edges travel in reserved lanes above the cards, never through intermediate tiers.
        result.HeaderHeight = Mathf.Max(24, settings.headingHeight) + skipEdges * 8;
        float bodyHeight = columns.Max(group => group.Count()) * (size.y + rowGap) - rowGap;
        foreach (var column in columns)
        {
            // A stable barycenter ordering keeps siblings near their prerequisites.
            var ordered = column.OrderBy(item => graph.Requirements[item].Length == 0 ? 0 :
                graph.Requirements[item].Average(p => -result.Positions[p].y)).ToArray();
            float columnHeight = ordered.Length * (size.y + rowGap) - rowGap;
            float top = settings.padding.y + result.HeaderHeight + (bodyHeight - columnHeight) / 2;
            for (int i = 0; i < ordered.Length; i++)
                result.Positions[ordered[i]] = new Vector2(settings.padding.x + column.Key * (size.x + columnGap), -top - i * (size.y + rowGap));
        }
        result.Size = new Vector2(settings.padding.x * 2 + (columns.Last().Key + 1) * size.x + columns.Last().Key * columnGap,
            settings.padding.y * 2 + result.HeaderHeight + bodyHeight);
        return result;
    }
}
