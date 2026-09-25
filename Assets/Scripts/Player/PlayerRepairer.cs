using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRepairer
{
    public void BindInputs()
    {
        InputManager.Instance.Actions.Player.Repair.performed += HandleTryRepair;
    }

    public void UnbindInputs()
    {
        InputManager.Instance.Actions.Player.Repair.performed -= HandleTryRepair;
    }

    private void HandleTryRepair(InputAction.CallbackContext ctx)
    {
        Turret currentTurret = TurretFinder.Instance.CurrentTurret;

        if (currentTurret == null)
            return;

        currentTurret.TryRepairTurret();
    }
}
