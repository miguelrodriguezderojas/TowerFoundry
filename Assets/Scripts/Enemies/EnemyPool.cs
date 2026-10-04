using System.Collections.Generic;
using UnityEngine;

// One pool per prefab, owned by the horde manager and its scene.
public sealed class EnemyPool : MonoBehaviour
{
    private readonly Queue<Enemy> available = new();
    private readonly HashSet<Enemy> borrowed = new();
    private Enemy prefab;
    private Transform staging;

    public int ActiveCount => borrowed.Count;
    public int AvailableCount => available.Count;

    public static EnemyPool Create(Enemy prefab, Transform parent)
    {
        var root = new GameObject($"{prefab.name} Pool");
        root.transform.SetParent(parent, false);
        var pool = root.AddComponent<EnemyPool>();
        pool.prefab = prefab;
        var stagingRoot = new GameObject("Inactive staging");
        stagingRoot.SetActive(false);
        stagingRoot.transform.SetParent(root.transform, false);
        pool.staging = stagingRoot.transform;
        return pool;
    }

    // Borrow inactive so the wave can track the enemy before registration events.
    public Enemy GetEnemy(Vector3 position, Quaternion rotation)
    {
        Enemy enemy = null;
        while (available.Count > 0 && enemy == null)
            enemy = available.Dequeue();

        if (enemy == null)
        {
            enemy = Instantiate(prefab, staging);
            enemy.gameObject.SetActive(false);
            enemy.transform.SetParent(transform, false);
            enemy.SetPool(this);
        }

        enemy.transform.SetPositionAndRotation(position, rotation);
        borrowed.Add(enemy);
        return enemy;
    }

    public void ReturnEnemy(Enemy enemy)
    {
        if (enemy == null || !borrowed.Remove(enemy)) return;
        enemy.ResetForPool();
        available.Enqueue(enemy);
    }
}
