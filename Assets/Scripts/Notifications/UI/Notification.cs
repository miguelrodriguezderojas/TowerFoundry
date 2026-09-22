using System.Collections;
using TMPro;
using UnityEngine;

public class Notification : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI header;

    [SerializeField]
    TextMeshProUGUI content;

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
        SetHeader(this.notificationData.Header);
        SetContent(this.notificationData.Content);
    }

    private void SetHeader(string header)
    {
        if (this.header.text == (header ?? string.Empty)) return;

        this.header.text = header;
        PlayUpdatedAnimation();
    }

    private void SetContent(string content)
    {
        if (this.content.text == (content ?? string.Empty)) return;

        this.content.text = content;
        PlayUpdatedAnimation();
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

        // Consecutive setters or rapid updates share a single, restarted pulse.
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
