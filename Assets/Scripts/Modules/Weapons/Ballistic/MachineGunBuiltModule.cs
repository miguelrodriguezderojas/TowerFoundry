using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    [SerializeField]
    private ParticleSystem muzzleParticles;

    public override void Initialize(Turret turret)
    {
        return;
    }

    protected override bool Shoot()
    {
        foreach(Transform muzzle in muzzleOrigins)
        {
            InitializeBullet(muzzle.position, muzzle.forward);
        }

        muzzleParticles.Play(true);

        return true;
    }
}
