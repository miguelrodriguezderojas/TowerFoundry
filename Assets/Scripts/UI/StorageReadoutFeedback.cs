using TMPro;
using UnityEngine;

/// <summary>Presentation only: steady digits with a gentle decorative pulse and update highlight.</summary>
public sealed class StorageReadoutFeedback : MonoBehaviour
{
    [SerializeField] private CanvasGroup decoration;
    [SerializeField] private TMP_Text amount;
    [SerializeField] private Color idleColor = new Color32(180, 234, 240, 255);
    [SerializeField] private Color updateColor = new Color32(240, 255, 255, 255);
    [SerializeField, Range(0, 1)] private float decorationAlpha = .72f;
    [SerializeField, Range(0, .2f)] private float pulseAmplitude = .06f;
    [SerializeField, Min(.1f)] private float pulsePeriod = 3.6f;
    [SerializeField, Min(.01f)] private float flashDuration = .32f;
    private float flashRemaining;
    private float phase;

    private void OnEnable()
    {
        phase = (GetEntityId().GetHashCode() & 255) * .0245f;
        flashRemaining = 0;
        Apply(0);
    }

    public void PlayUpdate()
    {
        flashRemaining = flashDuration;
        Apply(1);
    }

    private void Update()
    {
        flashRemaining = Mathf.Max(0, flashRemaining - Time.unscaledDeltaTime);
        Apply(Mathf.SmoothStep(0, 1, flashRemaining / Mathf.Max(.01f, flashDuration)));
    }

    private void Apply(float flash)
    {
        if (amount) amount.color = Color.Lerp(idleColor, updateColor, flash);
        if (decoration)
        {
            float pulse = Mathf.Sin(Time.unscaledTime * Mathf.PI * 2 / Mathf.Max(.1f, pulsePeriod) + phase);
            decoration.alpha = Mathf.Lerp(Mathf.Clamp01(decorationAlpha + pulse * pulseAmplitude), 1, flash);
        }
    }

    private void OnDisable()
    {
        flashRemaining = 0;
        if (amount) amount.color = idleColor;
        if (decoration) decoration.alpha = decorationAlpha;
    }
}
