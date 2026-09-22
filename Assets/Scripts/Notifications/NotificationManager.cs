using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance;

    private List<NotificationContainer> notificationContainers = new List<NotificationContainer>();

    [SerializeField]
    private NotificationUI notificationUI;

    private void Awake()
    {
        Instance = this;

        StateNotificationContainer stateNotificationContainer = new StateNotificationContainer(notificationUI.stateContainerUI);
        StayNotificationContainer stayNotificationContainer = new StayNotificationContainer(notificationUI.stayContainerUI);

        notificationContainers.Add(stateNotificationContainer);
        notificationContainers.Add(stayNotificationContainer);
    }

    public void Show(NotificationData notificationData)
    {
        NotificationContainer container = notificationContainers.FirstOrDefault(x => x.notificationType == notificationData.Type);

        if (container == null)
            return;

        container.Show(notificationData);
    }

    public void Hide(string id)
    {
        NotificationContainer container = notificationContainers.FirstOrDefault(x => x.activeNotifications.Any(y => y.NotificationId == id));

        if (container == null)
            return;

        container.Hide(id);
    }
}
