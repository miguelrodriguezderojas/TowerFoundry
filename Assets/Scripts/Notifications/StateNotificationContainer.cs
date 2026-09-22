using UnityEngine;

public class StateNotificationContainer : NotificationContainer
{
    private StateContainerUI stateContainerUI;

    public StateNotificationContainer(StateContainerUI stateContainerUI)
    {
        notificationType = NotificationType.State;
        this.stateContainerUI = stateContainerUI;
    }

    public override void Hide(string id)
    {
        
    }

    public override void Show(NotificationData request)
    {
        activeNotifications.Clear();
        activeNotifications.Add(request);

        stateContainerUI.Show(request);
    }
}
