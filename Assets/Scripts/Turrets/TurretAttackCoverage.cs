using UnityEngine;

public readonly struct TurretAttackCoverage
{
    public readonly Vector3 Origin;
    public readonly Vector3 Forward;
    public readonly float Range;
    public readonly float Angle;
    public Vector3 LeftLimit => Quaternion.AngleAxis(-Angle * 0.5f, Vector3.up) * Forward;
    public Vector3 RightLimit => Quaternion.AngleAxis(Angle * 0.5f, Vector3.up) * Forward;

    public TurretAttackCoverage(Transform origin, float range, float angle)
    {
        Origin = origin.position;
        Forward = origin.forward;
        Range = range;
        Angle = angle;
    }
}
