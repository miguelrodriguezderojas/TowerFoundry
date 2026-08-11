using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShotgunBuiltModule : WeaponBuiltModule
{
    [SerializeField] private float angleSpread;

    [SerializeField]
    private List<ParticleSystem> muzzleParticles;

    public override void Initialize(Turret turret)
    {
        return;
    }

    protected override bool Shoot()
    {
        int muzzleCount = muzzleOrigins.Count;

        for (int shell = 0; shell < projectilesPerShot; shell++)
        {
            float t = projectilesPerShot == 1 ? 0.5f : shell / (float)(projectilesPerShot - 1);

            float angle = Mathf.Lerp(-angleSpread * 0.5f, angleSpread * 0.5f, t);

            Vector3 direction =
                (Quaternion.AngleAxis(angle, aimOrigin.up) * aimOrigin.forward).normalized;

            int muzzleIndex = Mathf.FloorToInt(shell * muzzleCount / (float)projectilesPerShot);

            InitializeBullet(muzzleOrigins[muzzleIndex].position, direction);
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
