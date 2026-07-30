using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPathFollower
{
    private NavMeshAgent agent;

    private PathDefinition path;
    private int currentWaypoint;

    public event Action OnDestinationReached;

    public void Initialize(PathDefinition path, float moveSpeed, NavMeshAgent agent)
    {
        this.path = path;   
        this.agent = agent;
        agent.speed = moveSpeed;

        currentWaypoint = 0;
        agent.SetDestination(path.Waypoints[0].position);
    }

    public void Tick()
    {
        if (path == null)
            return;

        if (agent.pathPending)
            return;

        if (agent.remainingDistance > 0.2f)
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