using UnityEngine;

public abstract class FireBattery : BuiltModule
{
    protected WeaponBuiltModule weapon;

    public virtual void Initialize(WeaponBuiltModule weapon)
    {
        this.weapon = weapon;
    }

    public abstract void Tick(bool targetAcquired);

    public override void InitializeTurret(Turret turret)
    {
        turret.SetFireBattery(this);
    }
}