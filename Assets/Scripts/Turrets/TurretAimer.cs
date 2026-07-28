using System.Collections.Generic;
using UnityEngine;

public class TurretAimer
{
    private List<TurretRotator> turretRotators = new List<TurretRotator>();

    private Transform muzzleOrigin;

    public void SetRotators(List<TurretRotator> rotators)
    {
        turretRotators = rotators;
    }

    public void SetMuzzleOrigin(Transform muzzleOrigin)
    {
        this.muzzleOrigin = muzzleOrigin;
    }

    public void AimTo(Vector3 position, float rotationSpeed)
    {
        foreach(TurretRotator rotator in turretRotators)
        {
            rotator.RotateTo(position, muzzleOrigin.position, rotationSpeed);
        }

        DrawTargetRay(position);
        DrawAimRay(100f);
    }

    public void DrawTargetRay(Vector3 destination)
    {
        if (muzzleOrigin == null)
            return;

        Debug.DrawLine(muzzleOrigin.position, destination, Color.red);
    }

    public void DrawAimRay(float length = 100f)
    {
        if (muzzleOrigin == null) return;
        Debug.DrawLine(muzzleOrigin.position, muzzleOrigin.position + muzzleOrigin.forward * length, Color.blue);
    }
}
