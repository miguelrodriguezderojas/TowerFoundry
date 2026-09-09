using System;
using System.Collections.Generic;
using UnityEngine;

// Queries the physical shape along an entire step, independently of trigger callbacks.
public class ProjectileHitter : MonoBehaviour
{
    [SerializeField] private Projectile projectile;
    [SerializeField, Tooltip("Solid obstacle layers, intersected with the projectile layer collision matrix.")]
    private LayerMask obstacleLayers = ~0;

    private Collider shape;
    private SphereCollider sphere;
    private CapsuleCollider capsule;
    private Collider[] overlaps = new Collider[16];
    private RaycastHit[] hits = new RaycastHit[16];
    private readonly List<Contact> contacts = new();
    private readonly HashSet<Collider> hitColliders = new();

    private struct Contact
    {
        public Collider Collider;
        public Vector3 Point;
        public float Distance;
        public int Order;
    }

    public void ResetForShot()
    {
        if (shape == null)
        {
            shape = GetComponent<Collider>();
            sphere = shape as SphereCollider;
            capsule = shape as CapsuleCollider;
            if (sphere == null && capsule == null)
                throw new InvalidOperationException("ProjectileHitter requires a SphereCollider or CapsuleCollider.");
        }
        hitColliders.Clear();
        contacts.Clear();
        Array.Clear(overlaps, 0, overlaps.Length);
        Array.Clear(hits, 0, hits.Length);
    }

    public void Sweep(Vector3 origin, Vector3 direction, float distance)
    {
        contacts.Clear();
        GetGeometry(origin, out Vector3 a, out Vector3 b, out float radius);
        int layers = GetQueryLayers();
        if (layers == 0) return;

        int count;
        // Retry full buffers so dense groups cannot silently hide later targets.
        while (true)
        {
            count = sphere != null
                ? Physics.OverlapSphereNonAlloc(a, radius, overlaps, layers, QueryTriggerInteraction.Collide)
                : Physics.OverlapCapsuleNonAlloc(a, b, radius, overlaps, layers, QueryTriggerInteraction.Collide);
            if (count < overlaps.Length) break;
            Array.Resize(ref overlaps, overlaps.Length * 2);
        }
        Vector3 center = (a + b) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            var other = overlaps[i];
            if (IsCandidate(other))
                contacts.Add(new Contact { Collider = other, Point = other.ClosestPoint(center), Distance = 0f, Order = contacts.Count });
            overlaps[i] = null;
        }

        if (distance > 0f)
        {
            while (true)
            {
                count = sphere != null
                    ? Physics.SphereCastNonAlloc(a, radius, direction, hits, distance, layers, QueryTriggerInteraction.Collide)
                    : Physics.CapsuleCastNonAlloc(a, b, radius, direction, hits, distance, layers, QueryTriggerInteraction.Collide);
                if (count < hits.Length) break;
                Array.Resize(ref hits, hits.Length * 2);
            }
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (IsCandidate(hit.collider))
                    contacts.Add(new Contact { Collider = hit.collider, Point = hit.point, Distance = hit.distance, Order = contacts.Count });
                hits[i] = default;
            }
        }

        contacts.Sort(CompareContacts);
        for (int i = 0; i < contacts.Count && projectile.IsFlying; i++)
        {
            var contact = contacts[i];
            // Earlier impacts can kill/deactivate targets, so filter again before applying.
            if (!IsCandidate(contact.Collider) || !hitColliders.Add(contact.Collider)) continue;
            var enemy = contact.Collider.GetComponentInParent<Enemy>();
            projectile.SetFlightPosition(origin + direction * Mathf.Clamp(contact.Distance, 0f, distance));
            projectile.OnHit(enemy, contact.Point);
        }
        contacts.Clear();
    }

    private static int CompareContacts(Contact left, Contact right)
    {
        int distance = left.Distance.CompareTo(right.Distance);
        return distance != 0 ? distance : left.Order.CompareTo(right.Order);
    }

    private int GetQueryLayers()
    {
        int allowed = obstacleLayers.value | projectile.TargetLayers.value;
        int result = 0;
        for (int layer = 0; layer < 32; layer++)
            if ((allowed & (1 << layer)) != 0 && !Physics.GetIgnoreLayerCollision(gameObject.layer, layer))
                result |= 1 << layer;
        return result;
    }

    private bool IsCandidate(Collider other)
    {
        if (other == null || !other.enabled || !other.gameObject.activeInHierarchy || hitColliders.Contains(other))
            return false;
        if (other.transform.IsChildOf(projectile.transform) ||
            (projectile.IgnoredRoot != null && other.transform.IsChildOf(projectile.IgnoredRoot)) ||
            other.GetComponentInParent<Projectile>() != null)
            return false;
        var enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null) return projectile.CanHit(enemy, other.gameObject.layer);
        // Interaction zones and other utility triggers are not solid obstacles.
        return !other.isTrigger && (obstacleLayers.value & (1 << other.gameObject.layer)) != 0;
    }

    private void GetGeometry(Vector3 origin, out Vector3 a, out Vector3 b, out float radius)
    {
        Vector3 scale = transform.lossyScale;
        scale = new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        Vector3 offset = origin - projectile.transform.position;
        if (sphere != null)
        {
            a = b = transform.TransformPoint(sphere.center) + offset;
            radius = Mathf.Max(0.0001f, sphere.radius * Mathf.Max(scale.x, Mathf.Max(scale.y, scale.z)));
            return;
        }
        Vector3 axis = capsule.direction == 0 ? Vector3.right : capsule.direction == 1 ? Vector3.up : Vector3.forward;
        float axialScale = scale[capsule.direction];
        float radialScale = capsule.direction == 0 ? Mathf.Max(scale.y, scale.z)
            : capsule.direction == 1 ? Mathf.Max(scale.x, scale.z) : Mathf.Max(scale.x, scale.y);
        radius = Mathf.Max(0.0001f, capsule.radius * radialScale);
        float halfSegment = Mathf.Max(0f, capsule.height * axialScale * 0.5f - radius);
        Vector3 center = transform.TransformPoint(capsule.center) + offset;
        Vector3 extent = transform.TransformDirection(axis).normalized * halfSegment;
        a = center + extent;
        b = center - extent;
    }
}
