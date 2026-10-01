using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Types/Explosive")]
public sealed class ExplosiveHitType : HitType
{
    // Presentation only; offensive values are always taken from the shot.
    [SerializeField] private GameObject explosionPrefab;
    public override HitTypeType Type => HitTypeType.Explosive;

    [SerializeField]
    private SoundDefinition explosionSfx;

    public override void Apply(Enemy target, Vector3 position, ProjectileRuntimeData data)
    {
        float radius = Mathf.Max(0f, data.Stats.explosionRadius);
        if (radius <= 0f) return;
        // No fixed buffer limit: dense hordes must not silently lose targets.
        var colliders = Physics.OverlapSphere(position, radius, data.TargetLayers, QueryTriggerInteraction.Collide);
        var targets = new HashSet<Enemy>();
        foreach (var collider in colliders)
        {
            var enemy = collider.GetComponentInParent<Enemy>();
            if (enemy != null) targets.Add(enemy);
        }
        foreach (var enemy in targets) data.ApplyDamage(enemy, data.Stats.explosionDamage, position);
        if (explosionPrefab != null)
        {
            var vfx = Instantiate(explosionPrefab, position, Quaternion.identity);
            vfx.transform.localScale *= radius * 2f;
        }

        if (explosionSfx != null)
        {
            AudioManager.Instance.Play(explosionSfx, position);
        }
    }
}
