using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RocketLauncherBuiltModule : WeaponBuiltModule
{
    private float RocketDelay
    {
        get
        {
            float burstTime = CurrentShotInterval * 0.9f;

            return burstTime / muzzleOrigins.Count;
        }
    }

    public override bool IsBusy => firingRoutine != null;

    private Coroutine firingRoutine;

    protected override void Start()
    {
        projectilesPerShot = muzzleOrigins.Count;

        base.Start();
    }

    protected override bool Shoot()
    {
        if (firingRoutine != null)
            return false;

        firingRoutine = StartCoroutine(FireSequence());

        return true;
    }

    private IEnumerator FireSequence()
    {
        float delay = RocketDelay;

        for (int i = 0; i < muzzleOrigins.Count; i++)
        {
            InitializeBullet(muzzleOrigins[i].position, muzzleOrigins[i].forward);

            if (muzzleFlashVFX != null)
            {
                PooledMuzzleFlash instanceMuzzleFlash = muzzleFlashPool.GetMuzzleFlashVFX();
                instanceMuzzleFlash.transform.SetPositionAndRotation(muzzleOrigins[i].position, muzzleOrigins[i].rotation);
            }

            if (i < muzzleOrigins.Count - 1)
                yield return new WaitForSeconds(delay);
        }

        firingRoutine = null;
    }

    public override void Initialize(Turret turret)
    {
        return;
    }
}
