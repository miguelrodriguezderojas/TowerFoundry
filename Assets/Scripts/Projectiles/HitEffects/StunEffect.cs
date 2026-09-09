using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Stun")]
public sealed class StunEffect : HitEffect
{
    public override HitEffectType Type => HitEffectType.Stun;
    public override void Apply(Enemy enemy, Vector3 position, WeaponFireStats stats)
    {
        if (enemy != null) enemy.StopMovement(stats.stunDuration);
    }
}
