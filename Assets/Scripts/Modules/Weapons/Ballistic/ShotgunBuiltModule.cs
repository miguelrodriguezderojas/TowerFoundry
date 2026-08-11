using System.Collections.Generic;
using UnityEngine;

public class ShotgunBuiltModule : WeaponBuiltModule
{
    [SerializeField] private float angleSpread;

    public override void Initialize(Turret turret)
    {
        throw new System.NotImplementedException();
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

        return true;
    }
}
