using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public sealed class EnemyMovement
{
    private NavMeshAgent agent;
    private Enemy enemy;

    private List<MovementSlow> slows = new();

    private MovementSlow strongestSlow;

    // Percentage of movement speed removed: 75 means moving at 25% speed.
    public float SlowPercent => strongestSlow?.Amount ?? 0f;
    public event Action<float> SlowChanged;

    public NavMeshAgent Agent => agent;

    public Vector3 Velocity => agent.velocity;

    private SpawnDirection spawnDirection;

    public SpawnDirection SpawnDirection => spawnDirection;

    private Vector3 currentDestination;

    public Vector3 CurrentDestination => currentDestination;

    public EnemyMovement(Enemy enemy, SpawnDirection spawnDirection)
    {
        this.enemy = enemy;

        this.agent = enemy.Agent;

        this.spawnDirection = spawnDirection;

        currentDestination = Vector3.zero;

        agent.speed = enemy.EnemyDefinition.moveSpeed;

        Stop();
    }

    public void Tick()
    {
        RemoveExpiredSlows();
    }

    public void SetDestination(Vector3 destination)
    {
        currentDestination = destination;

        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void Stop()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) 
            return;
        agent.isStopped = true;
        agent.ResetPath();
    }

    public void AddSlowMovement(MovementSlow slow)
    {
        if (slow == null || slow.Amount <= 0f || slow.ExpiresAt <= Time.time)
            return;

        RemoveExpiredSlows();
        slows.Add(slow);

        if (strongestSlow == null || strongestSlow.Amount < slow.Amount)
            SetStrongestSlow(slow);
    }

    private void SetStrongestSlow(MovementSlow slow)
    {
        float previous = SlowPercent;
        strongestSlow = slow;

        ApplyStrongestSlow();
        if (!Mathf.Approximately(previous, SlowPercent))
            SlowChanged?.Invoke(SlowPercent);
    }

    private void ApplyStrongestSlow()
    {
        agent.speed = enemy.EnemyDefinition.moveSpeed * (1f - SlowPercent / 100f);
    }

    private void RemoveExpiredSlows()
    {
        bool removed = false;
        for (int i = slows.Count - 1; i >= 0; i--)
        {
            if (slows[i].ExpiresAt > Time.time) continue;
            slows.RemoveAt(i);
            removed = true;
        }
        if (!removed) return;

        MovementSlow strongest = null;
        foreach (var slow in slows)
            if (strongest == null || slow.Amount > strongest.Amount)
                strongest = slow;
        SetStrongestSlow(strongest);
    }

    public Vector3 GetInterceptPosition(Vector3 shooterPosition, float projectileSpeed, bool aimFloor)
    {
        Vector3 targetPosition = enemy.AimOrigin.position;

        if (aimFloor) 
            targetPosition.y = enemy.transform.position.y;

        Vector3 targetVelocity = Velocity;

        Vector3 toTarget = targetPosition - shooterPosition;
        float a = targetVelocity.sqrMagnitude - projectileSpeed * projectileSpeed;
        float b = 2f * Vector3.Dot(toTarget, targetVelocity);
        float c = toTarget.sqrMagnitude;
        if (targetVelocity.sqrMagnitude < 0.001f) return targetPosition;
        float time;
        if (Mathf.Abs(a) < 0.001f)
        {
            if (Mathf.Abs(b) < 0.001f) return targetPosition;
            time = -c / b;
            if (time < 0f) return targetPosition;
        }
        else
        {
            float discriminant = b * b - 4f * a * c;
            if (discriminant < 0f) return targetPosition;
            float sqrt = Mathf.Sqrt(discriminant);
            float t1 = (-b - sqrt) / (2f * a);
            float t2 = (-b + sqrt) / (2f * a);
            time = float.MaxValue;
            if (t1 > 0f) time = t1;
            if (t2 > 0f && t2 < time) time = t2;
            if (time == float.MaxValue) return targetPosition;
        }

        Vector3 intercept = targetPosition + targetVelocity * time;

        if (aimFloor) 
            intercept.y = enemy.transform.position.y;

        return intercept;
    }
}

public class MovementSlow
{
    public MovementSlow(float amount, float duration)
    {
        this.Amount = Mathf.Clamp(amount, 0f, 100f);
        this.ExpiresAt = Time.time + duration;
    }

    public float Amount { get; }
    public float ExpiresAt { get; }
}
