using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StayContainerUI : MonoBehaviour
{
    [SerializeField]
    private Notification stayNotificationPrefab;

    [SerializeField]
    private Transform parentTransform;

    private List<Notification> activeNotifications = new List<Notification>();

    public void AddNotification(NotificationData notificationData)
    {
        Notification notification = Instantiate(stayNotificationPrefab, parentTransform);

        notification.SetNotification(notificationData);

        activeNotifications.Add(notification);
    }

    public void UpdateNotification(NotificationData notificationData)
    {
        Notification existingNotification = activeNotifications.FirstOrDefault(x => x.notificationData.NotificationId == notificationData.NotificationId);

        existingNotification.SetNotification(notificationData);
    }

    public void RemoveNotification(NotificationData notificationData)
    {
        Notification existingNotification = activeNotifications.FirstOrDefault(x => x.notificationData.NotificationId == notificationData.NotificationId);

        activeNotifications.Remove(existingNotification);

        Destroy(existingNotification.gameObject);
    }
}
