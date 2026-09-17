using RainbowArt.CleanFlatUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Styles the existing EntryStateUI readout without subscribing to or changing its target.
/// Destruction is read from the label already controlled by EntryStateUI.
/// </summary>
[DisallowMultipleComponent]
public sealed class EntryStatePresentation : MonoBehaviour
{
    [SerializeField] private ProgressBar progressBar;
    [SerializeField] private TMP_Text destroyedText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text integrityText;
    [SerializeField] private Image integrityFill;
    [SerializeField] private Image integrityTrack;
    [SerializeField] private Image statusIndicator;
    [SerializeField] private Image edgeAccent;
    [SerializeField] private Image surface;

    private static readonly Color Online = new Color32(105, 222, 206, 255);
    private static readonly Color Damaged = new Color32(244, 189, 100, 255);
    private static readonly Color Critical = new Color32(255, 115, 100, 255);
    private float lastRatio = -1f;
    private bool lastDestroyed;

    private void OnEnable()
    {
        lastRatio = -1f;
    }

    private void LateUpdate()
    {
        if (!progressBar || !destroyedText)
            return;

        bool destroyed = destroyedText.gameObject.activeSelf;
        float ratio = destroyed || progressBar.MaxValue <= 0f
            ? 0f
            : Mathf.Clamp01(progressBar.CurrentValue / progressBar.MaxValue);

        if (ratio == lastRatio && destroyed == lastDestroyed)
            return;

        lastRatio = ratio;
        lastDestroyed = destroyed;
        Color accent = destroyed || ratio <= .35f ? Critical : ratio <= .7f ? Damaged : Online;

        if (statusText)
        {
            statusText.gameObject.SetActive(!destroyed);
            statusText.text = ratio <= .35f ? "CRITICAL" : ratio <= .7f ? "DAMAGED" : "ONLINE";
            statusText.color = accent;
        }

        if (integrityText)
        {
            // Match the existing progress bar's integer percentage convention.
            integrityText.SetText("{0}%", Mathf.FloorToInt(ratio * 100f));
            integrityText.color = accent;
        }

        destroyedText.color = Critical;
        if (integrityFill) integrityFill.color = accent;
        if (statusIndicator) statusIndicator.color = accent;
        if (edgeAccent) edgeAccent.color = accent;
        if (integrityTrack)
            integrityTrack.color = destroyed ? new Color32(75, 31, 33, 255) : new Color32(28, 53, 62, 255);
        if (surface)
            surface.color = destroyed ? new Color32(38, 19, 25, 248) : new Color32(13, 30, 39, 248);
    }
}
