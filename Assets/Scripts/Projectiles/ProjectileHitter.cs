using System.Collections.Generic;
using UnityEngine;

public class ProjectileHitter : MonoBehaviour
{
    [SerializeField]
    private Projectile projectile;

    [SerializeField]
    private float raycastDistance = 5f;

    private Rigidbody rb;
    private Collider projectileCollider;

    private readonly List<Collider> ignoredColliders = new();

    private void Awake()
    {
        rb = projectile.GetComponent<Rigidbody>();
        projectileCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == projectileCollider)
            return;

        if (ignoredColliders.Contains(other))
            return;

        Vector3 direction = rb.linearVelocity.normalized;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        Vector3 rayOrigin =
            transform.position - direction * raycastDistance;

        Ray ray = new Ray(rayOrigin, direction);

        if (!other.Raycast(ray, out RaycastHit hit, raycastDistance * 2f))
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        projectile.OnHit(enemy, hit.point);

        if (projectile.remainingPiercings >= 0)
        {
            Physics.IgnoreCollision(
                projectileCollider,
                other,
                true
            );

            ignoredColliders.Add(other);
        }
    }

    public void ResetIgnoredColliders()
    {
        foreach (Collider collider in ignoredColliders)
        {
            if (collider != null)
            {
                Physics.IgnoreCollision(
                    projectileCollider,
                    collider,
                    false
                );
            }
        }

        ignoredColliders.Clear();
    }
}