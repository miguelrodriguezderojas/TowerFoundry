using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public sealed class EnemyMovement
{
    private readonly NavMeshAgent agent;
    private readonly EnemyDefinition definition;
    private readonly List<MovementSlow> slows = new();
    private float stunnedUntil;

    private struct MovementSlow
    {
        public float Amount;
        public float ExpiresAt;
    }

    public NavMeshAgent Agent => agent;
    public Vector3 Velocity => agent == null ? Vector3.zero : agent.velocity;

    private bool isStunned = false;
    public bool IsStunned => isStunned;

    public EnemyMovement(NavMeshAgent agent, EnemyDefinition definition)
    {
        this.agent = agent;
        this.definition = definition;
        Reset();
    }

    public void Reset()
    {
        slows.Clear();
        stunnedUntil = 0f;
        isStunned = false;
        if (agent == null || definition == null) return;
        agent.speed = definition.moveSpeed;
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.velocity = Vector3.zero;
            agent.isStopped = false;
        }
    }

    public void Update(float time)
    {
        if (agent == null || definition == null) return;

        float strongest = 0f;
        for (int i = slows.Count - 1; i >= 0; i--)
        {
            if (slows[i].ExpiresAt <= time)
                slows.RemoveAt(i);
            else
                strongest = Mathf.Max(strongest, slows[i].Amount);
        }

        if(time < stunnedUntil)
        {
            agent.speed = 0f;
        }
        else
        {
            agent.speed = definition.moveSpeed * (1f - strongest);
            isStunned = false;
        }
    }

    public void SetDestination(Vector3 destination)
    {
        if (agent == null || !agent.isOnNavMesh) return;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
        agent.isStopped = true;
        agent.ResetPath();
    }

    public void Resume()
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.isStopped = false;
    }

    public bool IsWithinRange(Vector3 targetPosition, float range)
    {
        Vector3 offset = targetPosition - agent.transform.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= range * range;
    }

    public bool IsPathCompleteAndNear(float tolerance)
    {
        if (agent == null || agent.pathPending) return false;
        return agent.pathStatus == NavMeshPathStatus.PathComplete &&
               agent.remainingDistance <= agent.stoppingDistance + tolerance;
    }

    public void StopMovement(float duration)
    {
        if (duration <= 0f) return;
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + duration);
        isStunned = true;
        Update(Time.time);
    }

    public void SlowMovement(float amount, float duration)
    {
        if (amount <= 0f || duration <= 0f) return;
        slows.Add(new MovementSlow { Amount = Mathf.Clamp01(amount), ExpiresAt = Time.time + duration });
        Update(Time.time);
    }

}
