using UnityEngine;

public class StateContainerUI : MonoBehaviour
{
    [SerializeField]
    private Notification stateNotification;

    public void Show(NotificationData notificationData)
    {
        stateNotification.SetHeader(notificationData.Header);
        stateNotification.SetContent(notificationData.Content);
        stateNotification.gameObject.SetActive(true);
    }
}
