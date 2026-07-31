using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    protected override void Shoot()
    {
        Transform muzzleOrigin = muzzleOrigins.FirstOrDefault();

        if (muzzleOrigin == null)
            return;

        InitializeBullet(muzzleOrigin.position, muzzleOrigin.forward);
    }
}
