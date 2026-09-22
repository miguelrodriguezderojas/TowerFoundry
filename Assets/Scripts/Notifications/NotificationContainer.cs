using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class NotificationContainer
{
    public NotificationType notificationType;
    public List<NotificationData> activeNotifications;
    public abstract void Show(NotificationData request);
    public abstract void Hide(string id);
    public event Action<NotificationData> OnNotificationCreated;
    public void NotifyEventCreated(NotificationData notification)
    {
        OnNotificationCreated?.Invoke(notification);
    }
}
