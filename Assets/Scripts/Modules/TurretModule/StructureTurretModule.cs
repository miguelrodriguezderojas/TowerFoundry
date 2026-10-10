using System.Collections.Generic;
using UnityEngine;

public class StructureTurretModule : TurretModule
{
    [Header("Turret Rotators")]
    [SerializeField]
    private List<TurretRotator> turretRotators = new List<TurretRotator>();

    public override void InitializeTurret(Turret turret)
    {
        turret.SetTurretRotators(turretRotators);
    }

    public override void RemoveFromTurret(Turret turret)
    {
        turret.ClearTurretRotators();
    }
}
