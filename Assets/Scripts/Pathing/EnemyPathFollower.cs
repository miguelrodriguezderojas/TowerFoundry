using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPathFollower
{
    private const float WaypointReachedDistance = 0.2f;

    private NavMeshAgent agent;

    private PathDefinition path;
    private int currentWaypoint;

    private float stopTimer;

    private float slowTimer;

    private float currentSpeedMultiplier = 1f;

    private float originalSpeed;

    public event Action OnDestinationReached;

    public PathDefinition Path => path;

    public float CurrentSpeed => agent.velocity.magnitude;

    public float DistanceTravelled
    {
        get
        {
            if (path == null)
                return 0f;

            if (currentWaypoint <= 0)
                return 0f;

            if (currentWaypoint >= path.Waypoints.Count)
                return path.TotalLength;

            Vector3 segmentStart = path.Waypoints[currentWaypoint - 1].position;
            Vector3 segmentEnd = path.Waypoints[currentWaypoint].position;

            Vector3 segment = segmentEnd - segmentStart;
            float segmentLength = segment.magnitude;

            if (segmentLength <= Mathf.Epsilon)
                return path.GetDistanceToWaypoint(currentWaypoint - 1);

            Vector3 toAgent = agent.transform.position - segmentStart;

            float distanceIntoSegment = Mathf.Clamp(
                Vector3.Dot(toAgent, segment.normalized),
                0f,
                segmentLength);

            return path.GetDistanceToWaypoint(currentWaypoint - 1) + distanceIntoSegment;
        }
    }

    public void Initialize(PathDefinition path, float moveSpeed, NavMeshAgent agent)
    {
        this.path = path;
        this.agent = agent;

        originalSpeed = moveSpeed;
        agent.speed = moveSpeed;

        agent.Warp(path.Waypoints[0].position);

        currentWaypoint = 1;
        agent.SetDestination(path.Waypoints[1].position);
    }

    public void StopMovement(float time)
    {
        stopTimer = Mathf.Max(stopTimer, time);
        agent.isStopped = true;
    }

    public void SlowMovement(float amount, float time)
    {
        slowTimer = Mathf.Max(slowTimer, time);
        currentSpeedMultiplier = Mathf.Min(currentSpeedMultiplier, amount);

        agent.speed = originalSpeed * currentSpeedMultiplier;
    }

    public void Tick()
    {
        if (path == null || agent.pathPending)
            return;

        if (stopTimer > 0f)
        {
            stopTimer -= Time.deltaTime;

            if (stopTimer <= 0f)
            {
                stopTimer = 0f;
                agent.isStopped = false;
            }

            return;
        }

        if(slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;

            if(slowTimer <= 0f)
            {
                slowTimer = 0f;
                agent.speed = originalSpeed;
                currentSpeedMultiplier = 1f;
            }
        }

        if (agent.remainingDistance > WaypointReachedDistance)
            return;

        currentWaypoint++;

        if (currentWaypoint >= path.Waypoints.Count)
        {
            ReachGoal();
            return;
        }

        agent.SetDestination(path.Waypoints[currentWaypoint].position);
    }

    private void ReachGoal()
    {
        OnDestinationReached?.Invoke();
    }
}