using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One masked UI mesh behind the cards. Orthogonal routes track their RectTransforms.</summary>
[ExecuteAlways]
[RequireComponent(typeof(CanvasRenderer))]
public class TechTreeConnectionUI : MaskableGraphic
{
    [Serializable]
    public class Edge
    {
        public RectTransform from, to;
        public TechTreeItemDefinition prerequisite, dependent;
        public int tierSpan;
        public Color color;
    }

    [SerializeField] private List<Edge> edges = new();
    [SerializeField, Min(1)] private float thickness = 3;
    [SerializeField] private Color inactiveColor = new Color32(65, 88, 99, 255);
    [SerializeField] private Color activeColor = new Color32(97, 224, 194, 255);
    [SerializeField] private Color availableColor = new Color32(255, 184, 89, 255);
    private readonly List<Vector2> lastEndpoints = new();
    public IReadOnlyList<Edge> Edges => edges;

    public void SetEdges(List<Edge> value)
    {
        edges = value;
        raycastTarget = false;
        lastEndpoints.Clear();
        SetVerticesDirty();
    }

    public void RefreshStates(Func<TechTreeItemDefinition, TechTreeItemState> getState)
    {
        foreach (var edge in edges)
            edge.color = getState(edge.prerequisite) != TechTreeItemState.Unlocked ? inactiveColor :
                getState(edge.dependent) == TechTreeItemState.Available ? availableColor : activeColor;
        SetVerticesDirty();
    }

    public Vector2 Endpoint(RectTransform node, bool output)
    {
        return rectTransform.InverseTransformPoint(node.TransformPoint(new Vector3(output ? node.rect.xMax : node.rect.xMin, node.rect.center.y)));
    }

    private void LateUpdate()
    {
        bool changed = lastEndpoints.Count != edges.Count * 2;
        if (changed) { lastEndpoints.Clear(); for (int i = 0; i < edges.Count * 2; i++) lastEndpoints.Add(Vector2.zero); }
        for (int i = 0; i < edges.Count; i++)
        {
            if (edges[i].from == null || edges[i].to == null) continue;
            var a = Endpoint(edges[i].from, true);
            var b = Endpoint(edges[i].to, false);
            changed |= lastEndpoints[i * 2] != a || lastEndpoints[i * 2 + 1] != b;
            lastEndpoints[i * 2] = a;
            lastEndpoints[i * 2 + 1] = b;
        }
        if (changed) SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        int lane = 0;
        foreach (var edge in edges)
        {
            if (edge.from == null || edge.to == null) continue;
            var a = Endpoint(edge.from, true);
            var b = Endpoint(edge.to, false);
            if (edge.tierSpan <= 1)
            {
                float middle = (a.x + b.x) / 2;
                Segment(vh, a, new Vector2(middle, a.y), edge.color);
                Segment(vh, new Vector2(middle, a.y), new Vector2(middle, b.y), edge.color);
                Segment(vh, new Vector2(middle, b.y), b, edge.color);
            }
            else
            {
                float gutter = Mathf.Min(36, Mathf.Max(12, (b.x - a.x) / (edge.tierSpan * 4)));
                float top = -32 - lane++ * 8;
                var p = new Vector2(a.x + gutter, a.y);
                var q = new Vector2(b.x - gutter, b.y);
                Segment(vh, a, p, edge.color);
                Segment(vh, p, new Vector2(p.x, top), edge.color);
                Segment(vh, new Vector2(p.x, top), new Vector2(q.x, top), edge.color);
                Segment(vh, new Vector2(q.x, top), q, edge.color);
                Segment(vh, q, b, edge.color);
            }
            Segment(vh, b + new Vector2(-8, 5), b, edge.color);
            Segment(vh, b + new Vector2(-8, -5), b, edge.color);
        }
    }

    private void Segment(VertexHelper vh, Vector2 a, Vector2 b, Color tint)
    {
        if ((b - a).sqrMagnitude < .01f) return;
        var normal = new Vector2(-(b - a).y, (b - a).x).normalized * thickness * .5f;
        int start = vh.currentVertCount;
        vh.AddVert(a - normal, tint, Vector2.zero);
        vh.AddVert(a + normal, tint, Vector2.zero);
        vh.AddVert(b + normal, tint, Vector2.zero);
        vh.AddVert(b - normal, tint, Vector2.zero);
        vh.AddTriangle(start, start + 1, start + 2);
        vh.AddTriangle(start, start + 2, start + 3);
    }
}
