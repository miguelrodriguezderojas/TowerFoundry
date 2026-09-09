using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] protected Rigidbody rb;
    [SerializeField] private ProjectileHitter hitter;
    private ProjectilePool projectilePool;
    private ProjectileRuntimeData data;
    private readonly HashSet<Enemy> hitTargets = new();
    private float remainingLifetime, travelledDistance;
    private Vector3 previousPosition;
    public int remainingPiercings { get; private set; }
    public bool IsFlying { get; private set; }
    public Transform IgnoredRoot { get; private set; }

    public void SetPool(ProjectilePool pool) => projectilePool = pool;

    public virtual void Initialize(Vector3 position, Vector3 direction, ProjectileRuntimeData runtimeData, Transform ignoredRoot = null)
    {
        data = runtimeData;
        IgnoredRoot = ignoredRoot;
        if (rb == null) rb = GetComponent<Rigidbody>();
        transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction));
        previousPosition = position;
        travelledDistance = 0f;
        remainingLifetime = data.Stats.ProjectileLifetime;
        remainingPiercings = Mathf.Max(0, data.Stats.projectilePiercings);
        hitTargets.Clear();
        hitter.ResetIgnoredColliders();
        IsFlying = true;
        gameObject.SetActive(true);
        rb.linearVelocity = direction * data.Stats.projectileSpeed;
        rb.angularVelocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (!IsFlying) return;
        remainingLifetime -= Time.fixedDeltaTime;
        travelledDistance += Vector3.Distance(previousPosition, rb.position);
        previousPosition = rb.position;
        if (remainingLifetime <= 0f || travelledDistance >= data.Stats.range) ReturnProjectile();
    }

    public bool CanHit(Enemy enemy, int layer) => enemy == null ||
        (enemy.IsAlive && (data.TargetLayers.value & (1 << layer)) != 0 && !hitTargets.Contains(enemy));

    protected virtual void ReturnProjectile()
    {
        IsFlying = false;
        if (projectilePool != null) projectilePool.ReturnProjectile(this);
        else ResetForPool();
    }

    public void ResetForPool()
    {
        IsFlying = false;
        hitter.ResetIgnoredColliders();
        hitTargets.Clear();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        data = null;
        IgnoredRoot = null;
        gameObject.SetActive(false);
    }

    public virtual void OnHit(Enemy enemy, Vector3 impactPoint)
    {
        if (!IsFlying || (enemy != null && !hitTargets.Add(enemy))) return;
        foreach (var type in data.HitTypes) type.Apply(enemy, impactPoint, data);
        if (data.ImpactPrefab != null) Instantiate(data.ImpactPrefab, impactPoint, Quaternion.identity);
        remainingPiercings--;
        if (remainingPiercings < 0) ReturnProjectile();
    }
}
