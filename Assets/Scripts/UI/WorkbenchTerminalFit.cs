using UnityEngine;

/// <summary>Keeps the monitor's authored layout readable across screen aspect ratios.</summary>
[ExecuteAlways, RequireComponent(typeof(RectTransform))]
public class WorkbenchTerminalFit : MonoBehaviour
{
    [SerializeField] private Vector2 referenceSize = new Vector2(1680, 900);
    [SerializeField, Min(0)] private float margin = 48;

    private void OnEnable() => Fit();
    private void OnRectTransformDimensionsChange() => Fit();
    private void LateUpdate() => Fit();

    private void Fit()
    {
        var rect = (RectTransform)transform;
        if (!(rect.parent is RectTransform parent) || referenceSize.x <= 0 || referenceSize.y <= 0) return;
        float scale = Mathf.Max(0.01f, Mathf.Min((parent.rect.width - margin * 2) / referenceSize.x,
            (parent.rect.height - margin * 2) / referenceSize.y));
        Vector3 target = new Vector3(scale, scale, 1);
        if (rect.localScale != target) rect.localScale = target;
    }
}
