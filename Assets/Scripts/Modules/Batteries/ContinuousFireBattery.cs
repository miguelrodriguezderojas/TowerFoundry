using UnityEngine;

public class ContinuousFireBattery : FireBattery
{
    float nextShot;

    public override void Tick(bool canFire)
    {
        if (Time.time < nextShot)
            return;

        nextShot = Time.time + weapon.ShotInterval;

        if (!canFire)
            return;

        weapon.Fire();
    }
}