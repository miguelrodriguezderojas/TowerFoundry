using System;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileHitter : MonoBehaviour
{
    [Tooltip("Default, World, Enemy and Floor. Also filtered by the detector's collision matrix.")]
    [SerializeField] private LayerMask impactLayers = (1 << 3) | (1 << 8) | (1 << 14);

    public event Action<ProjectileHitData> OnProjectileHit;

    private Rigidbody body;
    private SphereCollider sphere;
    private CapsuleCollider capsule;
    private int collisionMask;
    private bool hasHit;
    private Vector3 previousCenter;

    private HashSet<Enemy> ignoredEnemies;

    public void SetIgnoredEnemies(HashSet<Enemy> enemies)
    {
        ignoredEnemies = enemies;
    }

    private void Awake()
    {
        body = GetComponentInParent<Rigidbody>();
        sphere = GetComponent<SphereCollider>();
        capsule = GetComponent<CapsuleCollider>();
    }

    private void OnEnable()
    {
        ResetHitter();

        for (int layer = 0; layer < 32; layer++)
        {
            if (layer == gameObject.layer || Physics.GetIgnoreLayerCollision(gameObject.layer, layer))
                collisionMask &= ~(1 << layer);
        }
    }

    public void ResetHitter()
    {
        hasHit = false;
        previousCenter = GetCenter();
        collisionMask = impactLayers;
    }

    private void FixedUpdate()
    {
        if (hasHit || body == null)
            return;

        previousCenter = GetCenter();
        Vector3 displacement = body.linearVelocity * Time.fixedDeltaTime;
        float distance = displacement.magnitude;

        if (distance <= Mathf.Epsilon)
            return;

        Vector3 direction = displacement / distance;
        if (TrySweep(direction, distance, out RaycastHit hit))
            ReportHit(hit.collider, hit.point, hit.normal);
    }

    private bool TrySweep(Vector3 direction, float distance, out RaycastHit hit)
    {
        if (sphere != null)
        {
            return Physics.SphereCast(previousCenter, GetRadius(), direction, out hit,
                distance, collisionMask, QueryTriggerInteraction.Ignore);
        }

        if (capsule != null)
        {
            Vector3 scale = transform.lossyScale;
            Vector3 localAxis = capsule.direction == 0 ? Vector3.right
                : capsule.direction == 1 ? Vector3.up : Vector3.forward;
            float axisScale = Mathf.Abs(scale[capsule.direction]);
            float radius = GetRadius();
            float halfSegment = Mathf.Max(0f, capsule.height * axisScale * 0.5f - radius);
            Vector3 offset = transform.TransformDirection(localAxis) * halfSegment;

            return Physics.CapsuleCast(previousCenter - offset, previousCenter + offset,
                radius, direction, out hit, distance, collisionMask, QueryTriggerInteraction.Ignore);
        }

        hit = default;
        return false;
    }

    // Triggers cover contacts that begin overlapped or are missed by the sweep.
    private void OnTriggerEnter(Collider other)
    {
        if (hasHit || other.isTrigger || other.attachedRigidbody == body
            || (collisionMask & (1 << other.gameObject.layer)) == 0)
            return;

        Vector3 center = GetCenter();
        Vector3 displacement = center - previousCenter;
        float distance = displacement.magnitude;
        Vector3 direction = transform.forward;
        if (distance > Mathf.Epsilon)
            direction = displacement / distance;
        else if (body != null && body.linearVelocity.sqrMagnitude > Mathf.Epsilon)
            direction = body.linearVelocity.normalized;

        if (other.Raycast(new Ray(previousCenter, direction), out RaycastHit hit, distance + GetRadius()))
            ReportHit(other, hit.point, hit.normal);
        else
            ReportHit(other, center, -direction);
    }

    private void ReportHit(Collider other, Vector3 point, Vector3 normal)
    {
        if (hasHit)
            return;

        // Subscribers can immediately return this projectile to its pool.
        
        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null && ignoredEnemies != null && ignoredEnemies.Contains(enemy))
            return;

        hasHit = true;

        if (enemy == null)
            RefineSurfaceContact(other, ref point, ref normal);

        OnProjectileHit?.Invoke(new ProjectileHitData
        {
            Enemy = enemy,
            ImpactPoint = point,
            ImpactNormal = normal.normalized,
        });
    }

    private void RefineSurfaceContact(Collider other, ref Vector3 point, ref Vector3 normal)
    {
        if (normal.sqrMagnitude <= Mathf.Epsilon)
            return;

        Vector3 outward = normal.normalized;
        float offset = GetRadius() + 0.01f;
        Ray ray = new Ray(point + outward * offset, -outward);

        if (other.Raycast(ray, out RaycastHit hit, offset * 2f))
        {
            point = hit.point;
            normal = hit.normal;
        }
    }

    private Vector3 GetCenter()
    {
        Vector3 localCenter = sphere != null ? sphere.center
            : capsule != null ? capsule.center : Vector3.zero;
        return transform.TransformPoint(localCenter);
    }

    private float GetRadius()
    {
        Vector3 scale = transform.lossyScale;
        if (sphere != null)
            return sphere.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));

        if (capsule != null)
        {
            float perpendicularScale = Mathf.Max(Mathf.Abs(scale[(capsule.direction + 1) % 3]),
                Mathf.Abs(scale[(capsule.direction + 2) % 3]));
            return capsule.radius * perpendicularScale;
        }

        return 0f;
    }
}

public struct ProjectileHitData
{
    public Enemy Enemy;

    public Vector3 ImpactPoint;

    public Vector3 ImpactNormal;
}
