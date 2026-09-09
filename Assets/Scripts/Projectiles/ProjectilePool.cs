using System.Collections.Generic;
using UnityEngine;

public sealed class ProjectilePool : MonoBehaviour
{
    private readonly Queue<Projectile> available = new();
    private readonly HashSet<Projectile> borrowed = new();
    private bool retired;
    public Projectile Prefab { get; private set; }

    public static ProjectilePool Create(Projectile prefab, float shotsPerMinute, int projectilesPerShot, float lifetime)
    {
        var root = new GameObject($"{prefab.name} Pool");
        if (PoolingManager.Instance != null)
            root.transform.SetParent(PoolingManager.Instance.GetProjectilesPoolsParent());
        var pool = root.AddComponent<ProjectilePool>();
        pool.Prefab = prefab;
        int size = Mathf.Clamp(Mathf.CeilToInt(shotsPerMinute / 60f * Mathf.Max(1, projectilesPerShot) * lifetime * 2f), 1, 256);
        for (int i = 0; i < size; i++) pool.available.Enqueue(pool.CreateInstance());
        return pool;
    }

    private Projectile CreateInstance()
    {
        var staging = new GameObject("Projectile staging");
        staging.SetActive(false);
        staging.transform.SetParent(transform);
        var projectile = Instantiate(Prefab, staging.transform);
        projectile.gameObject.SetActive(false);
        projectile.transform.SetParent(transform);
        projectile.SetPool(this);
        Destroy(staging);
        return projectile;
    }

    public Projectile GetProjectile()
    {
        if (retired) throw new System.InvalidOperationException("Cannot borrow from a retired projectile pool.");
        var projectile = available.Count > 0 ? available.Dequeue() : CreateInstance();
        borrowed.Add(projectile);
        return projectile;
    }

    public void ReturnProjectile(Projectile projectile)
    {
        if (!borrowed.Remove(projectile)) return;
        projectile.ResetForPool();
        if (retired)
        {
            Destroy(projectile.gameObject);
            if (borrowed.Count == 0) Destroy(gameObject);
        }
        else available.Enqueue(projectile);
    }

    // Retiring a source does not invalidate projectiles already in flight.
    public void Retire()
    {
        retired = true;
        while (available.Count > 0) Destroy(available.Dequeue().gameObject);
        if (borrowed.Count == 0) Destroy(gameObject);
    }
}
