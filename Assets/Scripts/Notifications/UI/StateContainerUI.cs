using UnityEngine;

public class StateContainerUI : MonoBehaviour
{
    [SerializeField]
    private Notification stateNotification;

    public void Show(NotificationData notificationData)
    {
        stateNotification.SetNotification(notificationData);
        stateNotification.gameObject.SetActive(true);
    }
}
