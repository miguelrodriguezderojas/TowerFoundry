using UnityEngine;

public class ContinuousFireBattery : FireBattery
{
    private float nextShotTime;

    public override void Tick(bool canFire)
    {
        if (!canFire)
            return;

        if (Time.time < nextShotTime)
            return;

        if (!weapon.Fire())
            return;

        nextShotTime = Time.time + weapon.CurrentShotInterval;
    }
}