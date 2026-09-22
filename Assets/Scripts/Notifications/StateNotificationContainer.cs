using UnityEngine;

public class StateNotificationContainer : NotificationContainer
{
    private NotificationData currentStateNotification;

    public StateNotificationContainer()
    {
        notificationType = NotificationType.State;
    }

    public override void Hide(string id)
    {
        currentStateNotification = null;
    }

    public override void Show(NotificationData request)
    {
        currentStateNotification = request;

        NotifyEventCreated(currentStateNotification);
    }
}
