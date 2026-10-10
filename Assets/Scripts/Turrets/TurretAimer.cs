using System.Collections.Generic;
using UnityEngine;

public class TurretAimer
{
    private readonly List<TurretRotator> turretRotators = new();

    private Transform aimOrigin;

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

    public void ClearRotators()
    {
        turretRotators.Clear();
    }

    public void SetAimOrigin(Transform aimOrigin)
    {
        this.aimOrigin = aimOrigin;
    }

    public void ClearAimOrigin()
    {
        this.aimOrigin = null;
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

    public void Tick()
    {
        if (!hasAimPoint || aimOrigin == null)
        {
            State = AimState.Idle;
            return;
        }

        foreach (TurretRotator rotator in turretRotators)
        {
            rotator.RotateTo(aimPoint, aimOrigin.position, rotationSpeed);
        }

        State = IsLocked() ? AimState.Locked : AimState.Rotating;

        DrawDebug();
    }

    private bool IsLocked()
    {
        Vector3 desiredDirection = (aimPoint - aimOrigin.position).normalized;

        float angle = Vector3.Angle(aimOrigin.forward, desiredDirection);

        return angle <= LockAngle;
    }

    private void DrawDebug()
    {
        Debug.DrawLine(
            aimOrigin.position,
            aimPoint,
            Color.red);

        Debug.DrawRay(
            aimOrigin.position,
            aimOrigin.forward * 100f,
            Color.blue);
    }
}

public enum AimState
{
    Idle,
    Rotating,
    Locked
}