using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Projectile : MonoBehaviour, IPoolablePrefab
{
    [SerializeField] 
    protected Rigidbody rb;

    [SerializeField] 
    private ProjectileHitter hitter;

    private PrefabPool projectilePool;

    private PrefabPool impactPool;

    private readonly HashSet<Enemy> hitTargets = new();

    private ProjectileStatsRuntime projectileStatsRuntime;

    private ProjectileImpactResolver projectileImpactResolver;

    [Header("Bounce")]
    [SerializeField, Min(0f)] private float bounceDelay = 0.2f;

    [Header("Impact Prefabs")]
    [SerializeField]
    private AreaOfEffect aoePrefab;

    [SerializeField]
    private Explosion explosionPrefab;

    private float expiresAt;

    private void Awake()
    {
        projectileImpactResolver = new ProjectileImpactResolver();
        hitter.SetIgnoredEnemies(hitTargets);
    }

    private void Update()
    {
        if (expiresAt == 0f)
            return;

        if (Time.time >= expiresAt)
            ReturnProjectile();
    }

    public virtual void Initialize(Vector3 origin, Vector3 direction, ProjectileStats projectileStats, PrefabPool impactVfxPool, float lifetime)
    {
        projectileStatsRuntime = InitializeRuntimeStats(projectileStats);

        transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));

        gameObject.SetActive(true);

        impactPool = impactVfxPool;

        expiresAt = Time.time + lifetime;

        rb.linearVelocity = direction.normalized * projectileStatsRuntime.projectileSpeed;

        hitter.OnProjectileHit += HandleOnProjectileHit;
    }

    public void ResetForPool()
    {
        StopAllCoroutines();
        gameObject.SetActive(false);

        hitTargets.Clear();

        rb.linearVelocity = Vector3.zero;

        expiresAt = 0f;

        hitter.OnProjectileHit -= HandleOnProjectileHit;
    }

    protected virtual void ReturnProjectile()
    {
        if (projectilePool != null) 
            projectilePool.Return(this);
    } 
    
    private void HandleOnProjectileHit(ProjectileHitData hitData)
    {
        PlayImpactVfx(hitData);

        if (hitData.Enemy != null)
            if(!hitTargets.Contains(hitData.Enemy))
                hitTargets.Add(hitData.Enemy);

        projectileImpactResolver.ResolveImpact(projectileStatsRuntime, hitData, explosionPrefab, aoePrefab);

        if(projectileStatsRuntime.remainingSeekings > 0)
        {
            TryRedirectProjectile(hitData);
        }
        else
        {
            ReturnProjectile();
        }
    }

    private void PlayImpactVfx(ProjectileHitData hitData)
    {
        PoolableParticleSystem impactPrefab = (PoolableParticleSystem)impactPool.Rent();

        impactPrefab.Play(hitData.ImpactPoint, Quaternion.identity, Vector3.one);
    }

    private ProjectileStatsRuntime InitializeRuntimeStats(ProjectileStats projectileStats)
    {
        ProjectileStatsRuntime projectileStatsRuntime = new ProjectileStatsRuntime()
        {
            projectileSpeed = projectileStats.projectileSpeed,
            directDamage = projectileStats.directDamage,
            explosionRadius = projectileStats.explosionRadius,
            explosionDamage = projectileStats.explosionDamage,
            aoeRadius = projectileStats.aoeRadius,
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

    private void TryRedirectProjectile(ProjectileHitData hitData)
    {
        List<Enemy> candidates = new List<Enemy>();

        EnemiesFinder.GetEnemiesInRadius(hitData.ImpactPoint, projectileStatsRuntime.seekingsRadius, LayerMaskUtilities.GetLayerMaskFromName("Enemy"), candidates);

        Enemy candidate = candidates.FirstOrDefault(enemy => enemy != null && enemy.IsAlive && !hitTargets.Contains(enemy));

        if (candidate == null)
        {
            ReturnProjectile();
        }
        else
        {
            StartCoroutine(RedirectProjectile(candidate));
        }
    }

    private IEnumerator RedirectProjectile(Enemy enemy)
    {
        StopProjectile();

        AddLifeTime(enemy.transform.position);

        projectileStatsRuntime.remainingSeekings--;


        yield return new WaitForSeconds(bounceDelay);

        if (enemy == null || !enemy.IsAlive)
        {
            ReturnProjectile();
            yield break;
        }

        AcquireTarget(enemy);
    }

    private void AddLifeTime(Vector3 target)
    {
        float distance = Vector3.Distance(transform.position, target);

        float speed = projectileStatsRuntime.projectileSpeed;

        float extraLifetime = distance / speed;

        expiresAt = Time.time + bounceDelay + extraLifetime * 1.2f;
    }

    private void StopProjectile()
    {
        hitter.ResetHitter();

        rb.linearVelocity = Vector3.zero;
    }

    private void AcquireTarget(Enemy enemy)
    {
        Vector3 destination = enemy.GetInterceptPosition(transform.position, projectileStatsRuntime.projectileSpeed, false);

        Vector3 direction = destination - transform.position;

        transform.rotation = Quaternion.LookRotation(direction);

        rb.linearVelocity = direction.normalized * projectileStatsRuntime.projectileSpeed;
    }

    public void InitializePool(PrefabPool prefabPool)
    {
        projectilePool = prefabPool;
    }

    public void OnRent()
    {
        return;
    }

    public void OnReturn()
    {
        ResetForPool();
    }
}
