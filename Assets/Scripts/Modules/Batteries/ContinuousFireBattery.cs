using UnityEngine;

public class ContinuousFireBattery : MonoBehaviour
{
    //private float nextShotTime;

    //public override void Initialize(WeaponBuiltModule weapon)
    //{
    //    base.Initialize(weapon);
    //    nextShotTime = 0f;
    //}

    //public override void Tick(bool targetAcquired, float precision, float maxDeviationAngle)
    //{
    //    if (!targetAcquired)
    //    {
    //        weapon.SetAttackingTarget(false);
    //        return;
    //    }

    //    weapon.SetAttackingTarget(true);

    //    if (Time.time < nextShotTime)
    //    {
    //        return;
    //    }

    //    if (!weapon.Fire(precision, maxDeviationAngle))
    //        return;

    //    nextShotTime = Time.time + weapon.CurrentShotInterval;
    //}
}