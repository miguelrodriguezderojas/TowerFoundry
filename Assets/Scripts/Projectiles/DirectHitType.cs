using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Types/Direct")]
public sealed class DirectHitType : HitType
{
    public override HitTypeType Type => HitTypeType.Direct;
    public override void Apply(Enemy target, Vector3 position, ProjectileRuntimeData data)
        => data.ApplyDamage(target, data.Stats.directDamage, position);
}
