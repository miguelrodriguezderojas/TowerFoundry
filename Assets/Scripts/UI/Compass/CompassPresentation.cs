using TMPro;
using UnityEngine;

/// <summary>Optional presentation layer; does not activate warnings or drive the compass.</summary>
public sealed class CompassPresentation : MonoBehaviour
{
    [SerializeField] private RectTransform compass;
    [SerializeField] private RectTransform glint;
    [SerializeField] private TMP_Text heading;
    [SerializeField] private RectTransform[] cardinalLabels;
    [SerializeField] private CanvasGroup[] warningGlows;
    [SerializeField, Range(0, .15f)] private float pulseAmplitude = .065f;
    [SerializeField, Min(.5f)] private float pulsePeriod = 3.6f;
    [SerializeField] private bool animate = true;
    private int lastHeading = -1;

    private void LateUpdate()
    {
        if (compass && heading)
        {
            int degrees = Mathf.RoundToInt(compass.localEulerAngles.z) % 360;
            if (degrees != lastHeading) { heading.text = degrees.ToString("000") + "°"; lastHeading = degrees; }
        }
        // Labels follow their positions on the dial but remain easy to read.
        if (cardinalLabels != null)
            foreach (var label in cardinalLabels) if (label) label.rotation = transform.rotation;
        if (glint) glint.localRotation = Quaternion.Euler(0, 0, animate ? -Time.unscaledTime * 9 : 0);
        float pulse = animate ? Mathf.Sin(Time.unscaledTime * Mathf.PI * 2 / Mathf.Max(.5f, pulsePeriod)) * pulseAmplitude : 0;
        if (warningGlows != null)
            foreach (var glow in warningGlows) if (glow) glow.alpha = .92f + pulse;
    }

    private void OnDisable()
    {
        lastHeading = -1;
        if (warningGlows != null) foreach (var glow in warningGlows) if (glow) glow.alpha = .92f;
    }
}
