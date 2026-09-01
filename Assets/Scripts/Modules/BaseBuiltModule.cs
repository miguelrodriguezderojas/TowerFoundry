using System.Collections.Generic;
using UnityEngine;

public class BaseBuiltModule : BuiltModule
{
    public List<TurretRotator> rotators;

    public override void InitializeTurret(Turret turret)
    {
        turret.SetTurretRotators(rotators);
    }
}
