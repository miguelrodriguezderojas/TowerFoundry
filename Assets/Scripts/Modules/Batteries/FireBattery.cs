using UnityEngine;

public abstract class FireBattery : BuiltModule
{
    protected WeaponBuiltModule weapon;

    public virtual void Initialize(WeaponBuiltModule weapon)
    {
        this.weapon = weapon;
    }

    public abstract void Tick(bool targetAcquired, float precision, float maxDeviationAngle);

    public override void DetachFromTurret()
    {
        Initialize(null);
    }

    public override void InitializeTurret(Turret turret)
    {
        turret.SetFireBattery(this);
    }
}
