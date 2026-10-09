using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] 
    protected Rigidbody rb;

    [SerializeField] 
    private ProjectileHitter hitter;

    private ProjectilePool projectilePool;

    private readonly HashSet<Enemy> hitTargets = new();

    public void SetPool(ProjectilePool pool) => projectilePool = pool;

    private ProjectileStatsRuntime projectileStatsRuntime;

    private ProjectileImpactResolver projectileImpactResolver;

    [Header("Impact Prefabs")]
    [SerializeField]
    private AreaOfEffect aoePrefab;

    [SerializeField]
    private Explosion explosionPrefab;

    private void Awake()
    {
        projectileImpactResolver = new ProjectileImpactResolver();
    }

    public virtual void Initialize(Vector3 origin, Vector3 direction, ProjectileStats projectileStats)
    {
        projectileStatsRuntime = InitializeRuntimeStats(projectileStats);

        transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));

        gameObject.SetActive(true);

        rb.linearVelocity = direction.normalized * projectileStatsRuntime.projectileSpeed;

        hitter.OnProjectileHit += HandleOnProjectileHit;
    }

    public void ResetForPool()
    {
        gameObject.SetActive(false);

        hitTargets.Clear();

        rb.linearVelocity = Vector3.zero;

        hitter.OnProjectileHit -= HandleOnProjectileHit;
    }

    protected virtual void ReturnProjectile()
    {
        if (projectilePool != null) 
            projectilePool.ReturnProjectile(this);
        else ResetForPool();
    } 
    
    private void HandleOnProjectileHit(ProjectileHitData hitData)
    {
        projectileImpactResolver.ResolveImpact(projectileStatsRuntime, hitData, explosionPrefab, aoePrefab);

        if(projectileStatsRuntime.remainingSeekings > 0)
        {
            //redirect projectile
            ReturnProjectile();
        }
        else
        {
            ReturnProjectile();
        }
    }

    private ProjectileStatsRuntime InitializeRuntimeStats(ProjectileStats projectileStats)
    {
        ProjectileStatsRuntime projectileStatsRuntime = new ProjectileStatsRuntime()
        {
            projectileSpeed = projectileStats.projectileSpeed,
            directDamage = projectileStats.directDamage,
            explosionRadius = projectileStats.explosionRadius,
            explosionDamage = projectileStats.explosionDamage,
            aoeRadius = projectileStats.aoeDuration,
            aoeDuration = projectileStats.aoeDuration,
            slow = projectileStats.slow,
            slowDuration = projectileStats.slowDuration,

            dot = projectileStats.dot,
            dotDuration = projectileStats.dotDuration,
            seekings = projectileStats.seekings,
            seekingsRadius = projectileStats.seekingsRadius,
            remainingSeekings = projectileStats.seekings
        };

        return projectileStatsRuntime;
    }
}
