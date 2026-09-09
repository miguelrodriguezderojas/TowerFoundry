using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Damage Over Time")]
public sealed class DamageOverTimeEffect : HitEffect
{
    public override HitEffectType Type => HitEffectType.DoT;
    public override void Apply(Enemy enemy, Vector3 position, WeaponFireStats stats)
    {
        if (enemy == null || stats.dotDamage <= 0f || stats.dotDuration <= 0f) return;
        enemy.TakeDamageOverTime(new DamageOverTime
        {
            DamagePerSecond = stats.dotDamage / stats.dotDuration,
            RemainingTime = stats.dotDuration
        });
    }
}

public struct DamageOverTime
{
    public float DamagePerSecond;
    public float RemainingTime;
}
