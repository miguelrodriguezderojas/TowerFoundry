using UnityEngine;

public class PipeWrench : Holdable, IInteractable
{
    private Turret currentTurret;

    public bool CanInteract => true;

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
        BindEvents();
    }

    public override void UseItem(Player player)
    {
        if (currentTurret == null)
            return;

        currentTurret.TryRepairTurret();
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);
        UnbindEvents();
    }

    private void BindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
    }

    private void UnbindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
    }

    private void HandleCurrentTurret(Turret turret)
    {
        currentTurret = turret;
    }
}
