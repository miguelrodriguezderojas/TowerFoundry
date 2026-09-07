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
    }

    public override void UseItem(Player player)
    {
        if (currentTurret == null)
            return;

        currentTurret.TryRepairTurret();
    }

    public override void BindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged += HandleCurrentTurret;
    }

    public override void UnbindEvents()
    {
        TurretFinder.Instance.OnCurrentTurretChanged -= HandleCurrentTurret;
    }

    private void HandleCurrentTurret(Turret turret)
    {
        currentTurret = turret;
    }
}
