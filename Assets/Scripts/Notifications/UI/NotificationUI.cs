using UnityEngine;

public class NotificationUI : CoordinatedUI
{
    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool IsHUD => true;

    public StateContainerUI stateContainerUI;

    public StayContainerUI stayContainerUI;
}
