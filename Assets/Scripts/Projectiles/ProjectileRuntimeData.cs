using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ProjectileRuntimeData
{
    public WeaponFireStats Stats { get; }
    public IReadOnlyList<HitType> HitTypes { get; }
    public IReadOnlyList<HitEffect> HitEffects { get; }
    public GameObject ImpactPrefab { get; }
    public LayerMask TargetLayers { get; }

    public ProjectileRuntimeData(WeaponFireStats stats, IEnumerable<HitType> hitTypes,
        IEnumerable<HitEffect> hitEffects, GameObject impactPrefab, LayerMask targetLayers)
    {
        Stats = stats;
        ImpactPrefab = impactPrefab;
        TargetLayers = targetLayers;
        var types = new List<HitType>();
        var ids = new HashSet<HitTypeType>();
        if (hitTypes != null)
            foreach (var type in hitTypes)
                if (type != null && type.Type != HitTypeType.None && ids.Add(type.Type)) types.Add(type);
        types.Sort((a, b) => a.Type.CompareTo(b.Type));
        var effects = new List<HitEffect>();
        var effectIds = new HashSet<HitEffectType>();
        if (hitEffects != null)
            foreach (var effect in hitEffects)
                if (effect != null && effectIds.Add(effect.Type)) effects.Add(effect);
        HitTypes = Array.AsReadOnly(types.ToArray());
        HitEffects = Array.AsReadOnly(effects.ToArray());
    }

    public void ApplyDamage(Enemy enemy, float amount, Vector3 position)
    {
        if (enemy == null || !enemy.IsAlive) return;
        // A valid hit can carry only status damage (the existing acid weapon).
        // Zero immediate damage must not disable DoT, slow or stun delivery.
        if (amount > 0f) enemy.TakeDamage(amount);
        if (!enemy.IsAlive) return;
        foreach (var effect in HitEffects) effect.Apply(enemy, position, Stats);
    }
}
