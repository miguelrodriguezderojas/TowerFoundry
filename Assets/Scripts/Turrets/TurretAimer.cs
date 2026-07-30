using System.Collections.Generic;
using UnityEngine;

public class TurretAimer
{
    private readonly List<TurretRotator> turretRotators = new();

    private Transform muzzleOrigin;

    private Vector3 aimPoint;

    private bool hasAimPoint;

    private float rotationSpeed;

    private const float LockAngle = 1f;

    public AimState State { get; private set; } = AimState.Idle;

    public bool TargetLocked => State == AimState.Locked;

    public void SetRotators(List<TurretRotator> rotators)
    {
        turretRotators.Clear();
        turretRotators.AddRange(rotators);
    }

    public void SetMuzzleOrigin(Transform muzzleOrigin)
    {
        this.muzzleOrigin = muzzleOrigin;
    }

    public void SetAimPoint(Vector3 point, float rotationSpeed)
    {
        aimPoint = point;
        this.rotationSpeed = rotationSpeed;
        hasAimPoint = true;
    }

    public void ClearAimPoint()
    {
        hasAimPoint = false;
        State = AimState.Idle;
    }

    public void Update()
    {
        if (!hasAimPoint || muzzleOrigin == null)
        {
            State = AimState.Idle;
            return;
        }

        foreach (TurretRotator rotator in turretRotators)
        {
            rotator.RotateTo(aimPoint, muzzleOrigin.position, rotationSpeed);
        }

        State = IsLocked() ? AimState.Locked : AimState.Rotating;

        DrawDebug();
    }

    private bool IsLocked()
    {
        Vector3 desiredDirection = (aimPoint - muzzleOrigin.position).normalized;

        float angle = Vector3.Angle(muzzleOrigin.forward, desiredDirection);

        return angle <= LockAngle;
    }

    private void DrawDebug()
    {
        Debug.DrawLine(
            muzzleOrigin.position,
            aimPoint,
            Color.red);

        Debug.DrawRay(
            muzzleOrigin.position,
            muzzleOrigin.forward * 100f,
            Color.blue);
    }
}

public enum AimState
{
    Idle,
    Rotating,
    Locked
}