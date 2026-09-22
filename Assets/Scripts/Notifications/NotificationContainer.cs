using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class NotificationContainer
{
    public NotificationType notificationType;
    public List<NotificationData> activeNotifications = new List<NotificationData>();
    public abstract void Show(NotificationData request);
    public abstract void Hide(string id);
}
