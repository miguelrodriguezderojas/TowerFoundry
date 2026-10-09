using System.Collections.Generic;
using UnityEngine;

public static class EnemiesFinder
{
    private static readonly Collider[] overlapBuffer = new Collider[128];

    public static void GetEnemiesInRadius(Vector3 position, float radius, LayerMask enemyLayer, List<Enemy> results)
    {
        results.Clear();

        int count = Physics.OverlapSphereNonAlloc(position, radius, overlapBuffer, enemyLayer, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            Enemy enemy = overlapBuffer[i].gameObject.GetComponentInParent<Enemy>();

            if(enemy != null)
                results.Add(enemy);
        }
    }
}
