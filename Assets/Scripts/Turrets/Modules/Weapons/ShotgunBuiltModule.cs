using System.Collections.Generic;
using UnityEngine;

public class ShotgunBuiltModule : WeaponBuiltModule
{
    [SerializeField] private float angleSpread;

    protected override void Shoot()
    {
        //for (int i = 0; i < muzzleOrigins.Count; i++)
        //{
        //    Transform muzzle = muzzleOrigins[i];

        //    int shellCount = GetShellsForMuzzle(i);

        //    FireSpread(muzzle, shellCount);
        //}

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
    }

    private void FireSpread(Transform muzzle, int shellCount)
    {
        if (shellCount == 1)
        {
            InitializeBullet(muzzle.position, muzzle.forward);

            return;
        }

        for (int i = 0; i < shellCount; i++)
        {
            float t = i / (float)(shellCount - 1);

            float angle = Mathf.Lerp(-angleSpread * 0.5f, angleSpread * 0.5f, t);

            Vector3 direction = (Quaternion.AngleAxis(angle, aimOrigin.up) * aimOrigin.forward).normalized;

            InitializeBullet(muzzle.position, direction);
        }
    }

    private int GetShellsForMuzzle(int muzzleIndex)
    {
        int muzzleCount = muzzleOrigins.Count;

        int baseAmount = projectilesPerShot / muzzleCount;
        int remainder = projectilesPerShot % muzzleCount;

        return baseAmount + (muzzleIndex < remainder ? 1 : 0);
    }
}
