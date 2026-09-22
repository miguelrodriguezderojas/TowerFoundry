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

        StateNotificationContainer stateNotificationContainer = new StateNotificationContainer();

        notificationContainers.Add(stateNotificationContainer);
        
        foreach (var container in notificationContainers)
        {
            container.OnNotificationCreated += HandleNotificationCreated;
        }
    }

    public void Show(NotificationData notificationData)
    {
        NotificationContainer container = notificationContainers.FirstOrDefault(x => x.notificationType == notificationData.Type);

        if (container == null)
            return;

        container.Show(notificationData);
    }

    public void Hide()
    {

    }

    private void HandleNotificationCreated(NotificationData notificationData)
    {
        notificationUI.ShowNotification(notificationData);
    }
}
