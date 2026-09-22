using UnityEngine;

public class NotificationData : MonoBehaviour
{
    public NotificationType Type;

    public string NotificationId;

    public string Header;

    public string Content;

    // Optional primary value for notifications with a dedicated counter.
    public string Counter;

    public Sprite Icon;
}
