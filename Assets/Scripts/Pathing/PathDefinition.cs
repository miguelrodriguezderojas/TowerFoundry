using System.Collections.Generic;
using UnityEngine;

public class PathDefinition : MonoBehaviour
{
    [SerializeField]
    private List<Transform> waypoints = new();

    public IReadOnlyList<Transform> Waypoints => waypoints;

    private readonly List<float> segmentLengths = new();
    private readonly List<float> cumulativeDistances = new();

    private float totalLength;

    public float TotalLength => totalLength;

    private void Awake()
    {
        RebuildCache();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        RebuildCache();
    }
#endif

    private void RebuildCache()
    {
        segmentLengths.Clear();
        cumulativeDistances.Clear();

        totalLength = 0f;

        if (waypoints == null || waypoints.Count == 0)
            return;

        cumulativeDistances.Add(0f);

        if (waypoints.Count < 2)
            return;

        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            if (waypoints[i] == null || waypoints[i + 1] == null)
            {
                segmentLengths.Add(0f);
                cumulativeDistances.Add(totalLength);
                continue;
            }

            float length = Vector3.Distance(
                waypoints[i].position,
                waypoints[i + 1].position);

            segmentLengths.Add(length);

            totalLength += length;

            cumulativeDistances.Add(totalLength);
        }
    }

    public Vector3 GetPositionAtDistance(float distance)
    {
        if (waypoints.Count == 0)
            return transform.position;

        if (waypoints.Count == 1)
            return waypoints[0].position;

        distance = Mathf.Clamp(distance, 0f, totalLength);

        for (int i = 0; i < segmentLengths.Count; i++)
        {
            float startDistance = cumulativeDistances[i];
            float endDistance = cumulativeDistances[i + 1];

            if (distance <= endDistance)
            {
                float segmentLength = segmentLengths[i];

                float t = segmentLength <= Mathf.Epsilon
                    ? 0f
                    : (distance - startDistance) / segmentLength;

                return Vector3.Lerp(
                    waypoints[i].position,
                    waypoints[i + 1].position,
                    t);
            }
        }

        return waypoints[^1].position;
    }

    public float GetDistanceToWaypoint(int waypointIndex)
    {
        waypointIndex = Mathf.Clamp(
            waypointIndex,
            0,
            cumulativeDistances.Count - 1);

        return cumulativeDistances[waypointIndex];
    }

    public float GetSegmentLength(int segmentIndex)
    {
        segmentIndex = Mathf.Clamp(
            segmentIndex,
            0,
            segmentLengths.Count - 1);

        return segmentLengths[segmentIndex];
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count == 0)
            return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.DrawSphere(waypoints[i].position, 0.2f);

            if (i < waypoints.Count - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position);
            }
        }
    }
}