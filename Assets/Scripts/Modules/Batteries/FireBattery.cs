using UnityEngine;

public abstract class FireBattery : MonoBehaviour
{
    protected WeaponBuiltModule weapon;

    public virtual void Initialize(WeaponBuiltModule weapon)
    {
        this.weapon = weapon;
    }

    //public void Tick(bool targetAcquired, float precision, float maxDeviationAngle);

    public void DetachFromTurret()
    {
        Initialize(null);
    }

    //public void InitializeTurret(Turret turret)
    //{
    //    turret.SetFireBattery(this);
    //}
}
