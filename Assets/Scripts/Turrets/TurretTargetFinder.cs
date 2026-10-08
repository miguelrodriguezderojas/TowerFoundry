using System.Linq;
using UnityEngine;

public class TurretTargetFinder
{
    private TargetFinderMode targetFinderMode;

    private Transform turretTransform;

    public TurretTargetFinder(TargetFinderMode targetFinderMode, Transform turretTransform)
    {
        this.targetFinderMode = targetFinderMode;
        this.turretTransform = turretTransform;
    }

    public void SetTargetFinderMode(TargetFinderMode mode)
    {
        targetFinderMode = mode;
    }

    public Enemy AcquireNewTarget(float maxRange, float maxRotationAngle)
    {
        Enemy enemy = null;

        switch (targetFinderMode)
        {
            case TargetFinderMode.ClosestEnemy:
                enemy = FindClosestEnemy(maxRange, maxRotationAngle);
                break;

            case TargetFinderMode.StrongerEnemy:
                enemy = FindFirstEnemy(maxRange, maxRotationAngle);
                break;

            case TargetFinderMode.FurtherEnemy:
                enemy = FindLastEnemy(maxRange, maxRotationAngle);
                break;
        }

        return enemy;
    }

    private Enemy FindClosestEnemy(float maxRange, float maxRotationAngle)
    {
        Enemy bestTarget = null;
        float bestDistance = float.MaxValue;

        foreach (Enemy enemy in EnemyManager.Instance.GetEnemies())
        {
            if (!IsValidTarget(enemy, maxRange, maxRotationAngle))
                continue;

            float distance = (enemy.transform.position - turretTransform.position).sqrMagnitude;

            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestTarget = enemy;
            }
        }

        return bestTarget;
    }

    private Enemy FindFirstEnemy(float maxRange, float maxRotationAngle)
    {
        foreach (Enemy enemy in EnemyManager.Instance.GetEnemies())
        {
            if (IsValidTarget(enemy, maxRange, maxRotationAngle))
                return enemy;
        }

        return null;
    }

    private Enemy FindLastEnemy(float maxRange, float maxRotationAngle)
    {
        Enemy last = null;

        foreach (Enemy enemy in EnemyManager.Instance.GetEnemies())
        {
            if (IsValidTarget(enemy, maxRange, maxRotationAngle))
                last = enemy;
        }

        return last;
    }

    private bool IsValidTarget(Enemy enemy, float maxRange, float maxRotationAngle)
    {
        Vector3 direction = enemy.transform.position - turretTransform.position;

        // Alcance
        if (direction.sqrMagnitude > maxRange * maxRange)
            return false;

        // Ángulo horizontal
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return true;

        float angle = Vector3.SignedAngle(
            turretTransform.forward,
            direction.normalized,
            Vector3.up);

        return Mathf.Abs(angle) <= maxRotationAngle * 0.5f;
    }
}

public enum TargetFinderMode
{
    ClosestEnemy,
    StrongerEnemy,
    FurtherEnemy
}