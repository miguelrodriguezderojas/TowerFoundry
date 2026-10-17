using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public sealed class EnemyMovement
{
    private NavMeshAgent agent;
    private Enemy enemy;

    private List<MovementSlow> slows = new();

    private MovementSlow strongestSlow;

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

        Stop();
    }

    public void Tick()
    {
        if (strongestSlow == null)
            return;

        if(strongestSlow.ExpiresAt <= Time.time)
        {
            slows.Remove(strongestSlow);

            strongestSlow = FindStrongestSlow();

            ApplyStrongestSlow();

        }
    }

    public void SetDestination(Vector3 destination)
    {
        if (agent == null || !agent.isOnNavMesh) 
            return;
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
        slows.Add(slow);

        if (strongestSlow == null || strongestSlow.Amount < slow.Amount)
            SetStrongestSlow(slow);
    }

    private void SetStrongestSlow(MovementSlow slow)
    {
        strongestSlow = slow;

        ApplyStrongestSlow();
    }

    private void ApplyStrongestSlow()
    {
        float speed = enemy.EnemyDefinition.moveSpeed;

        if(slows.Count > 0)
        {
            speed = enemy.EnemyDefinition.moveSpeed * strongestSlow.Amount / 100f;
        }

        agent.speed = speed;
    }

    private MovementSlow FindStrongestSlow()
    {
        MovementSlow slow = null;

        if(slows.Count > 0)
        {
            slow = slows.OrderByDescending(x => x.Amount).FirstOrDefault();
        }

        return slow;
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
        this.Amount = amount;
        this.ExpiresAt = Time.time + duration;
    }

    public float Amount;
    public float ExpiresAt;
}