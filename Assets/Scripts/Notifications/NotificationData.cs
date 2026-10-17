using System;
using UnityEngine;

[Serializable]
public class NotificationData
{
    public NotificationType Type;

    public string NotificationId;

    public string Header;

    public string Content;

    // Optional primary value for notifications with a dedicated counter.
    public string Counter;

    public Sprite Icon;
}
