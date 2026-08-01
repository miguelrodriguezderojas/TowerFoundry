using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    protected override void Shoot()
    {
        foreach(Transform muzzle in muzzleOrigins)
        {
            InitializeBullet(muzzle.position, muzzle.forward);
        }
    }
}
