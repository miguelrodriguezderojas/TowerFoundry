using UnityEngine;

/// <summary>A short unscaled fade when the existing layout is opened.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class HologramReveal : MonoBehaviour
{
    private CanvasGroup group;
    private float elapsed;
    private void OnEnable()
    {
        group = GetComponent<CanvasGroup>();
        elapsed = 0;
        group.alpha = 0;
    }
    private void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        group.alpha = Mathf.SmoothStep(0, 1, elapsed / .16f);
    }
    private void OnDisable() { if (group) group.alpha = 1; }
}
