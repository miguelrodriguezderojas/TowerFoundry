using ProjectZima.PolygonModularTurretsPack;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    private Queue<Projectile> pool = new();

    private GameObject projectilesParent;

    public void CreatePool(WeaponBuiltModule weapon)
    {
        int size = CalculatePoolSize(weapon.projectileDefinition, weapon.shotsPerMinute * weapon.projectilesPerShot * weapon.GetMuzzlesCount());

        projectilesParent = new GameObject($"{weapon.GetModuleDefinition().moduleName} Pool");
        projectilesParent.transform.SetParent(PoolingManager.Instance.GetProjectilesPoolsParent());

        for (int i = 0; i < size; i++)
        {
            Projectile instance = Instantiate(weapon.projectileDefinition.projectilePrefab).GetComponent<Projectile>();
            instance.SetPool(this);

            instance.gameObject.SetActive(false);
            instance.transform.parent = projectilesParent.transform;

            pool.Enqueue(instance);
        }
    }

    private int CalculatePoolSize(ProjectileDefinition projectileDefinition, float shotsPerMinute)
    {
        float shotsPerSecond = shotsPerMinute / 60f;

        int poolSize = Mathf.CeilToInt(shotsPerSecond * projectileDefinition.lifetime);

        return poolSize * 2;
    }

    public Projectile GetProjectile()
    {
        if (pool.Count == 0)
            return null;

        Projectile projectile = pool.Dequeue();

        projectile.gameObject.SetActive(true);

        return projectile;
    }

    public void ReturnProjectile(Projectile projectile)
    {
        projectile.gameObject.SetActive(false);

        pool.Enqueue(projectile);
    }
}
