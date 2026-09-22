using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StayNotificationContainer : NotificationContainer
{
    private StayContainerUI stayContainerUI;

    public StayNotificationContainer(StayContainerUI stayContainerUI)
    {
        notificationType = NotificationType.Stay;
        this.stayContainerUI = stayContainerUI;
    }

    public override void Hide(string id)
    {
        NotificationData notification = activeNotifications.FirstOrDefault(x => x.NotificationId == id);

        stayContainerUI.RemoveNotification(notification);

        activeNotifications.Remove(notification);
    }

    public override void Show(NotificationData request)
    {
        bool alreadyExist = activeNotifications.Any(x => x.NotificationId == request.NotificationId);

        if (alreadyExist)
        {
            UpdateExistingNotification(request);
        }
        else
        {
            CreateNotification(request);
        }
    }

    private void CreateNotification(NotificationData request)
    {
        activeNotifications.Add(request);

        stayContainerUI.AddNotification(request);
    }

    private void UpdateExistingNotification(NotificationData request)
    {
        NotificationData notification = activeNotifications.FirstOrDefault(x => x.NotificationId == request.NotificationId);

        notification.Header = request.Header;

        stayContainerUI.UpdateNotification(request);
    }
}
