using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Slow")]
public sealed class SlowEffect : HitEffect
{
    public override HitEffectType Type => HitEffectType.Slow;
    public override void Apply(Enemy enemy, Vector3 position, WeaponFireStats stats)
    {
        if (enemy != null) enemy.SlowMovement(stats.slowAmount, stats.slowDuration);
    }
}
