using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    protected override bool Shoot()
    {
        foreach(Transform muzzle in muzzleOrigins)
        {
            InitializeBullet(muzzle.position, muzzle.forward);
        }

        return true;
    }
}
