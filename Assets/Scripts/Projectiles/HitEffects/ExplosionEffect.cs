using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Explosion", fileName = "Explosion")]

public class ExplosionEffect : HitEffect
{
    public List<HitEffect> explosionEffects;

    public float explosionRadius;

    public LayerMask enemyLayer;

    private static readonly Collider[] overlapResults = new Collider[64];

    [SerializeField]
    private GameObject explosionPrefab;

    public override void Apply(Enemy enemy, Vector3 position)
    {
        CreateExplosion(position, explosionRadius);
    }

    private void CreateExplosion(Vector3 position, float radius)
    {
        DrawDebugSphere(position, radius, Color.red, 2f);

        int count = Physics.OverlapSphereNonAlloc(position, radius, overlapResults, enemyLayer);

        for (int i = 0; i < count; i++)
        {
            Enemy enemy = overlapResults[i].GetComponentInParent<Enemy>();

            if (enemy != null)
                ApplyExplosionToEnemy(enemy, position);
        }

        InstantiateExplosionParticles(position);
    }

    private void ApplyExplosionToEnemy(Enemy enemy, Vector3 position)
    {
        foreach (HitEffect effect in explosionEffects)
        {
            effect.Apply(enemy, position);
        }
    }

    private void InstantiateExplosionParticles(Vector3 position)
    {
        GameObject explosion = Instantiate(explosionPrefab, position, Quaternion.identity);

        float scale = explosion.transform.localScale.x * explosionRadius * 2;
        explosion.transform.localScale = new Vector3(scale, scale, scale);
    }

    private void DrawDebugSphere(Vector3 center, float radius, Color color, float duration)
    {
        const int segments = 32;

        DrawCircle(center, Vector3.up, radius, color, duration, segments);       // XZ
        DrawCircle(center, Vector3.right, radius, color, duration, segments);    // YZ
        DrawCircle(center, Vector3.forward, radius, color, duration, segments);  // XY
    }

    private void DrawCircle(Vector3 center, Vector3 normal, float radius, Color color, float duration, int segments)
    {
        Quaternion rotation = Quaternion.LookRotation(normal);

        Vector3 previous = center + rotation * new Vector3(radius, 0, 0);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            Vector3 next = center + rotation * new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0);

            Debug.DrawLine(previous, next, color, duration);

            previous = next;
        }
    }
}
