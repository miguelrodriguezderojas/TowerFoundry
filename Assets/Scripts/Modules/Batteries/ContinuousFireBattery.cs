using UnityEngine;

public class ContinuousFireBattery : FireBattery
{
    private float nextShotTime;

    public override void Tick(bool targetAcquired)
    {
        if (!targetAcquired)
        {
            weapon.SetAttackingTarget(false);
            return;
        }

        weapon.SetAttackingTarget(true);

        if (Time.time < nextShotTime)
        {
            return;
        }
            
        if (!weapon.Fire())
            return;

        nextShotTime = Time.time + weapon.CurrentShotInterval;
    }
}