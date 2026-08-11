using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    [SerializeField]
    private List<ParticleSystem> muzzleParticles;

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

        PlayVFX();

        return true;
    }

    private void PlayVFX()
    {
        if (muzzleParticles != null && muzzleParticles.Count > 0)
        {
            foreach (ParticleSystem particle in muzzleParticles)
            {
                List<ParticleSystem> particleChilds = new List<ParticleSystem>();

                particleChilds = particle.transform.GetComponentsInChildren<ParticleSystem>().ToList();

                particle.Emit(1);

                if (particleChilds != null && particleChilds.Count > 0)
                {
                    foreach (ParticleSystem childParticle in particleChilds)
                    {
                        childParticle.Emit(1);
                    }
                }
            }
        }
    }
}
