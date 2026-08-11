using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    public override void Initialize(Turret turret)
    {
        throw new System.NotImplementedException();
    }

    protected override bool Shoot()
    {
        foreach(Transform muzzle in muzzleOrigins)
        {
            InitializeBullet(muzzle.position, muzzle.forward);
        }

        return true;
    }
}
