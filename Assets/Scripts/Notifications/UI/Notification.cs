using System.Collections;
using TMPro;
using UnityEngine;

public class Notification : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI header;

    [SerializeField]
    TextMeshProUGUI content;

    [SerializeField, Tooltip("Optional primary value, used by stay notifications.")]
    private TextMeshProUGUI counter;

    [SerializeField, Tooltip("Optional accent overlay; only this layer pulses, never the text.")]
    private CanvasGroup updateHighlight;

    [SerializeField, Range(0.2f, 0.5f)]
    private float updateDuration = 0.32f;

    private Coroutine updateAnimation;
    private bool pendingUpdate;

    [HideInInspector]
    public NotificationData notificationData;

    public void SetNotification(NotificationData notificationData)
    {
        this.notificationData = notificationData;
        bool changed = SetText(header, notificationData.Header);
        changed |= SetText(content, notificationData.Content);
        changed |= SetText(counter, notificationData.Counter);

        // Compare rendered values, not the data reference: containers may mutate it in place.
        // Refresh all fields before starting a single pulse.
        if (changed) PlayUpdatedAnimation();
    }

    private static bool SetText(TextMeshProUGUI target, string value)
    {
        value ??= string.Empty;
        if (!target || target.text == value) return false;

        target.text = value;
        return true;
    }

    private void OnEnable()
    {
        // The container assigns both fields before activating the notification.
        if (pendingUpdate) PlayUpdatedAnimation();
    }

    private void OnDisable()
    {
        StopUpdatedAnimation();
        pendingUpdate = false;
    }

    private void PlayUpdatedAnimation()
    {
        if (!updateHighlight) return;

        pendingUpdate = true;
        if (!isActiveAndEnabled) return;

        // Rapid updates share a single, restarted pulse.
        StopUpdatedAnimation();
        pendingUpdate = false;
        updateAnimation = StartCoroutine(AnimateUpdate());
    }

    private IEnumerator AnimateUpdate()
    {
        float duration = Mathf.Clamp(updateDuration, 0.2f, 0.5f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float pulse = progress < 0.2f
                ? Mathf.SmoothStep(0f, 1f, progress / 0.2f)
                : 1f - Mathf.SmoothStep(0f, 1f, (progress - 0.2f) / 0.8f);
            updateHighlight.alpha = pulse;
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        updateHighlight.alpha = 0f;
        updateAnimation = null;
    }

    private void StopUpdatedAnimation()
    {
        if (updateAnimation != null)
        {
            StopCoroutine(updateAnimation);
            updateAnimation = null;
        }

        if (updateHighlight) updateHighlight.alpha = 0f;
    }
}
