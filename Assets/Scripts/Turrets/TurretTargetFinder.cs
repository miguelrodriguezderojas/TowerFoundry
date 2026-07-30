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

    public Enemy AcquireNewTarget(float maxRange)
    {
        Enemy enemy = null;

        switch (targetFinderMode)
        {
            case TargetFinderMode.ClosestEnemy:
                enemy = FindClosestEnemy(maxRange);
                break;

            case TargetFinderMode.FirstEnemy:
                enemy = FindFirstEnemy(maxRange);
                break;

            case TargetFinderMode.LastEnemy:
                enemy = FindLastEnemy(maxRange);
                break;
        }

        return enemy;
    }

    private Enemy FindClosestEnemy(float maxRange)
    {
        Enemy bestTarget = null;

        float bestDistance = float.MaxValue;

        foreach (var enemy in EnemyManager.Instance.GetEnemies())
        {
            float distance = Vector3.Distance(
                turretTransform.position,
                enemy.transform.position);

            if (distance > maxRange)
                continue;

            if (distance < bestDistance)
            {
                bestTarget = enemy;
                bestDistance = distance;
            }
        }

        return bestTarget;
    }

    private Enemy FindFirstEnemy(float maxRange)
    {
        return EnemyManager.Instance.GetEnemies().FirstOrDefault();
    }

    private Enemy FindLastEnemy(float maxRange)
    {
        return EnemyManager.Instance.GetEnemies().LastOrDefault();
    }
}

public enum TargetFinderMode
{
    ClosestEnemy,
    FirstEnemy,
    LastEnemy
}