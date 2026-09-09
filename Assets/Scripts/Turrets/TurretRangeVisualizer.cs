using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public class TurretRangeVisualizer : MonoBehaviour
{
    [SerializeField, Range(16, 256)] private int segments = 96;
    [SerializeField, Min(0.001f)] private float lineWidth = 0.04f;
    [SerializeField] private Color rangeColor = Color.yellow;
    [SerializeField] private Color forwardColor = Color.green;
    [SerializeField] private Color limitColor = Color.red;
    [SerializeField] private Color inactiveColor = Color.gray;

    private Turret turret;
    private GameObject visualRoot;
    private Material material;
    private readonly LineRenderer[] lines = new LineRenderer[6];
    private Vector3[] circlePoints;
    private TurretAttackCoverage lastCoverage;
    private bool lastActive;
    private bool dirty = true;

    public void Show(Turret target)
    {
        if (turret == target) return;
        if (turret != null) turret.OnTurretUpdated -= MarkDirty;
        turret = target;
        if (turret != null) turret.OnTurretUpdated += MarkDirty;
        dirty = true;
        if (visualRoot != null) visualRoot.SetActive(false);
    }

    private void MarkDirty() => dirty = true;

    private void LateUpdate()
    {
        if (turret == null || turret.turretStats == null)
        {
            if (visualRoot != null) visualRoot.SetActive(false);
            return;
        }

        TurretAttackCoverage coverage = turret.GetAttackCoverage();
        if (coverage.Range <= 0f)
        {
            if (visualRoot != null) visualRoot.SetActive(false);
            return;
        }

        if (visualRoot == null) CreateLines();
        visualRoot.SetActive(true);
        // An independent root avoids inheriting UI scale or barrel rotation.
        visualRoot.transform.position = coverage.Origin;
        bool active = turret.IsTowerActive();
        bool geometryChanged = coverage.Range != lastCoverage.Range ||
            coverage.Angle != lastCoverage.Angle || coverage.Forward != lastCoverage.Forward ||
            circlePoints == null || circlePoints.Length != Mathf.Clamp(segments, 16, 256);
        if (geometryChanged) RebuildLines(coverage);
        if (dirty || active != lastActive)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                Color color = !active ? inactiveColor : i < 3 ? rangeColor : i == 3 ? forwardColor : limitColor;
                lines[i].startColor = lines[i].endColor = color;
                lines[i].widthMultiplier = Mathf.Max(0.001f, lineWidth);
            }
        }
        lastCoverage = coverage;
        lastActive = active;
        dirty = false;
    }

    private void CreateLines()
    {
        material = new Material(Resources.Load<Shader>("TurretRangeLines"));
        visualRoot = new GameObject("Turret attack coverage");
        for (int i = 0; i < lines.Length; i++)
        {
            GameObject child = new GameObject(i < 3 ? "Range ring" : i == 3 ? "Forward" : "Angle limit");
            child.transform.SetParent(visualRoot.transform, false);
            LineRenderer line = child.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = false;
            line.loop = i < 3;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            lines[i] = line;
        }
        dirty = true;
    }

    private void RebuildLines(TurretAttackCoverage coverage)
    {
        int count = Mathf.Clamp(segments, 16, 256);
        if (circlePoints == null || circlePoints.Length != count) circlePoints = new Vector3[count];
        for (int ring = 0; ring < 3; ring++)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                float x = Mathf.Cos(angle) * coverage.Range;
                float y = Mathf.Sin(angle) * coverage.Range;
                circlePoints[i] = ring == 0 ? new Vector3(x, 0f, y) :
                    ring == 1 ? new Vector3(x, y, 0f) : new Vector3(0f, x, y);
            }
            lines[ring].positionCount = count;
            lines[ring].SetPositions(circlePoints);
        }
        SetRay(lines[3], coverage.Forward * coverage.Range);
        SetRay(lines[4], coverage.LeftLimit * coverage.Range);
        SetRay(lines[5], coverage.RightLimit * coverage.Range);
        // At 360 degrees there are no boundaries; at zero they coincide.
        lines[4].enabled = coverage.Angle >= 0f && coverage.Angle < 360f;
        lines[5].enabled = coverage.Angle > 0f && coverage.Angle < 360f;
    }

    private static void SetRay(LineRenderer line, Vector3 end)
    {
        line.positionCount = 2;
        line.SetPosition(0, Vector3.zero);
        line.SetPosition(1, end);
    }

    private void OnValidate() => dirty = true;

    private void OnDisable()
    {
        if (visualRoot != null) visualRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (turret != null) turret.OnTurretUpdated -= MarkDirty;
        if (visualRoot != null) Destroy(visualRoot);
        if (material != null) Destroy(material);
    }
}
