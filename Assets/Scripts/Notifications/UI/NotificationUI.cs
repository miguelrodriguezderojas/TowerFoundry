using UnityEngine;

public class NotificationUI : MonoBehaviour
{
    [SerializeField]
    private StateContainerUI stateContainer;

    public void ShowNotification(NotificationData notificationData)
    {
        switch (notificationData.Type)
        {
            case NotificationType.State:
                stateContainer.Show(notificationData);
                break;
        }
    }
}
