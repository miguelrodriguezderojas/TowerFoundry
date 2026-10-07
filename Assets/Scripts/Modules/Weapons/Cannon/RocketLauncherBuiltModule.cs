using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RocketLauncherBuiltModule : MonoBehaviour
{
    //private float RocketDelay
    //{
    //    get
    //    {
    //        float burstTime = CurrentShotInterval * 0.9f;

    //        return burstTime / muzzleOrigins.Count;
    //    }
    //}

    //public override bool IsBusy => firingRoutine != null;

    //private Coroutine firingRoutine;

    //protected override void Start()
    //{
    //    projectilesPerShot = muzzleOrigins.Count;

    //    base.Start();
    //}

    //protected override bool Shoot(float precision, float maxDeviationAngle)
    //{
    //    if (firingRoutine != null)
    //        return false;

    //    firingRoutine = StartCoroutine(FireSequence(precision, maxDeviationAngle));

    //    return true;
    //}

    //private IEnumerator FireSequence(float precision, float maxDeviationAngle)
    //{
    //    float delay = RocketDelay;

    //    for (int i = 0; i < muzzleOrigins.Count; i++)
    //    {
    //        InitializeBullet(muzzleOrigins[i].position, muzzleOrigins[i].forward, precision, maxDeviationAngle);

    //        if (muzzleFlashVFX != null)
    //        {
    //            PooledMuzzleFlash instanceMuzzleFlash = muzzleFlashPool.GetMuzzleFlashVFX();
    //            instanceMuzzleFlash.transform.SetPositionAndRotation(muzzleOrigins[i].position, muzzleOrigins[i].rotation);
    //        }

    //        PlayShotSfx(muzzleOrigins[i]);

    //        if (i < muzzleOrigins.Count - 1)
    //            yield return new WaitForSeconds(delay);
    //    }

    //    firingRoutine = null;
    //}

    //public override void DetachFromTurret()
    //{
    //    base.DetachFromTurret();
    //    firingRoutine = null;
    //}

    //public override void Initialize(Turret turret)
    //{
    //    return;
    //}
}
