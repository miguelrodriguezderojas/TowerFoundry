using UnityEngine;
using UnityEngine.UI;

/// <summary>Resolution-independent HUD linework. Geometry only; owns no navigation or threat state.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class CompassTacticalGraphic : MaskableGraphic
{
    public enum Shape { Housing, Dial, Pointer, Threat, Sweep }
    [SerializeField] private Shape shape;
    public Shape Design { get => shape; set { shape = value; SetVerticesDirty(); } }
    static readonly Color Cyan = new Color32(105, 204, 218, 255);
    static readonly Color Ink = new Color32(224, 248, 250, 255);
    static readonly Color Amber = new Color32(255, 177, 86, 255);
    VertexHelper mesh;
    Vector2 origin;
    float scale;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); mesh = vh; origin = rectTransform.rect.center;
        float units = shape == Shape.Threat ? 28 : shape == Shape.Pointer ? 40 : 240;
        scale = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) / units;
        switch (shape)
        {
            case Shape.Housing:
                Disc(114, new Color(.025f, .055f, .072f, .72f));
                Disc(86, new Color(.02f, .045f, .06f, .25f));
                Arc(114, 0, 360, Cyan, .23f, 1);
                Arc(89, 0, 360, Cyan, .22f, 1);
                for (int i = 0; i < 4; i++)
                {
                    Arc(116, 22 + 90 * i, 68 + 90 * i, Cyan, .64f, 1.5f);
                    Arc(119, 30 + 90 * i, 60 + 90 * i, Cyan, .06f, 4);
                    Line(Polar(32, i * 90), Polar(45, i * 90), Cyan, .26f, 1);
                    Line(Polar(93, 45 + i * 90), Polar(97, 45 + i * 90), Cyan, .5f, 1);
                }
                Arc(29, 0, 360, Cyan, .2f, 1);
                break;
            case Shape.Dial:
                Arc(82, 0, 360, Cyan, .42f, 1);
                Arc(54, 0, 360, Cyan, .15f, 1);
                for (int i = 0; i < 72; i++)
                {
                    bool major = i % 6 == 0;
                    Line(Polar(major ? 73 : 78, i * 5), Polar(82, i * 5), Cyan, major ? .94f : .45f, major ? 1.7f : 1);
                }
                Line(new Vector2(-3, 87), new Vector2(3, 87), Ink, 1, 2);
                break;
            case Shape.Pointer:
                Triangle(new Vector2(0, 16), new Vector2(-8, -8), new Vector2(0, -3), Ink);
                Triangle(new Vector2(0, 16), new Vector2(0, -3), new Vector2(8, -8), Cyan);
                Line(new Vector2(-9, -14), new Vector2(9, -14), Cyan, .5f, 1);
                break;
            case Shape.Threat:
                var a = new Vector2(0, 11); var b = new Vector2(-11, -9); var c = new Vector2(11, -9);
                Triangle(a, b, c, new Color(.12f, .055f, .025f, .94f));
                Line(a, b, Amber, .12f, 5); Line(b, c, Amber, .12f, 5); Line(c, a, Amber, .12f, 5);
                Line(a, b, Amber, .98f, 1.5f); Line(b, c, Amber, .98f, 1.5f); Line(c, a, Amber, .98f, 1.5f);
                Line(new Vector2(0, 4), new Vector2(0, -2), Ink, 1, 2);
                Line(new Vector2(0, -4), new Vector2(0, -6), Amber, 1, 2);
                break;
            case Shape.Sweep:
                // A short perimeter glint, never a radar sweep across the view.
                for (int i = 0; i < 18; i++) Arc(89, i * 2, i * 2 + 2, Cyan, .018f * i, 1.8f);
                break;
        }
    }

    static Vector2 Polar(float radius, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * radius;
    }
    Color Tint(Color c, float alpha = 1) { c *= color; c.a *= alpha; return c; }
    void Vertex(Vector2 p, Color c) => mesh.AddVert(origin + p * scale, c, Vector2.zero);
    void Triangle(Vector2 a, Vector2 b, Vector2 c, Color tint)
    {
        int n = mesh.currentVertCount; tint = Tint(tint);
        Vertex(a, tint); Vertex(b, tint); Vertex(c, tint); mesh.AddTriangle(n, n + 1, n + 2);
    }
    void Line(Vector2 a, Vector2 b, Color tint, float alpha, float width)
    {
        Vector2 normal = new Vector2(-(b - a).y, (b - a).x).normalized * width * .5f;
        int n = mesh.currentVertCount; tint = Tint(tint, alpha);
        Vertex(a - normal, tint); Vertex(a + normal, tint); Vertex(b + normal, tint); Vertex(b - normal, tint);
        mesh.AddTriangle(n, n + 1, n + 2); mesh.AddTriangle(n, n + 2, n + 3);
    }
    void Arc(float r, float from, float to, Color tint, float alpha, float width)
    {
        int count = Mathf.CeilToInt((to - from) / 3);
        for (int i = 0; i < count; i++) Line(Polar(r, Mathf.Lerp(from, to, (float)i / count)), Polar(r, Mathf.Lerp(from, to, (float)(i + 1) / count)), tint, alpha, width);
    }
    void Disc(float radius, Color tint)
    {
        for (int i = 0; i < 120; i++) Triangle(Vector2.zero, Polar(radius, i * 3), Polar(radius, (i + 1) * 3), tint);
    }
}
