using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    public override void Initialize(Turret turret)
    {
        return;
    }

    protected override bool Shoot()
    {
        foreach(Transform muzzle in muzzleOrigins)
        {
            InitializeBullet(muzzle.position, muzzle.forward);

            if(muzzleFlashVFX != null)
            {
                PooledMuzzleFlash instanceMuzzleFlash = muzzleFlashPool.GetMuzzleFlashVFX();
                instanceMuzzleFlash.transform.SetPositionAndRotation(muzzle.position, muzzle.rotation);
            }
        }

        return true;
    }
}
