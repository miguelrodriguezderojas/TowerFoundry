using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] protected Rigidbody rb;
    [SerializeField] private ProjectileHitter hitter;
    private ProjectilePool projectilePool;
    private ProjectileRuntimeData data;
    private readonly HashSet<Enemy> hitTargets = new();
    private float remainingDistance;
    private Vector3 position, flightDirection;
    public int remainingPiercings { get; private set; }
    public bool IsFlying { get; private set; }
    public Transform IgnoredRoot { get; private set; }
    public LayerMask TargetLayers => data == null ? 0 : data.TargetLayers;

    public void SetPool(ProjectilePool pool) => projectilePool = pool;

    public virtual void Initialize(Vector3 origin, Vector3 direction, ProjectileRuntimeData runtimeData, Transform ignoredRoot = null)
    {
        data = runtimeData;
        IgnoredRoot = ignoredRoot;
        if (rb == null) rb = GetComponent<Rigidbody>();
        // Queries own movement and contact resolution; physics must not move us a second time.
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.detectCollisions = false;
        rb.interpolation = RigidbodyInterpolation.None;
        rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
        flightDirection = direction.normalized;
        position = origin;
        transform.SetPositionAndRotation(origin, Quaternion.LookRotation(flightDirection));
        rb.position = origin;
        rb.rotation = transform.rotation;
        remainingDistance = Mathf.Max(0f, data.Stats.range);
        remainingPiercings = Mathf.Max(0, data.Stats.projectilePiercings);
        hitTargets.Clear();
        hitter.ResetForShot();
        IsFlying = true;
        gameObject.SetActive(true);
        // Casts do not cover shapes already overlapping at the muzzle.
        hitter.Sweep(position, flightDirection, 0f);
    }

    private void FixedUpdate()
    {
        if (!IsFlying) return;
        float distance = Mathf.Min(remainingDistance, Mathf.Max(0f, data.Stats.projectileSpeed) * Time.fixedDeltaTime);
        Vector3 start = position;
        hitter.Sweep(start, flightDirection, distance);
        if (!IsFlying) return;
        SetFlightPosition(start + flightDirection * distance);
        remainingDistance = Mathf.Max(0f, remainingDistance - distance);
        // Resolve the last segment before expiry, including a hit at its endpoint.
        if (remainingDistance <= 0f || distance <= 0f) ReturnProjectile();
    }

    internal void SetFlightPosition(Vector3 value)
    {
        position = value;
        rb.position = value;
        transform.position = value;
    }

    public bool CanHit(Enemy enemy, int layer) => enemy == null ||
        (enemy.IsAlive && (TargetLayers.value & (1 << layer)) != 0 && !hitTargets.Contains(enemy));

    protected virtual void ReturnProjectile()
    {
        IsFlying = false;
        if (projectilePool != null) projectilePool.ReturnProjectile(this);
        else ResetForPool();
    }

    public void ResetForPool()
    {
        IsFlying = false;
        hitter.ResetForShot();
        hitTargets.Clear();
        remainingDistance = 0f;
        position = flightDirection = Vector3.zero;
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
