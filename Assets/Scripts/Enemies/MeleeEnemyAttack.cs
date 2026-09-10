using UnityEngine;

public sealed class MeleeEnemyAttack : EnemyAttack
{
    public MeleeEnemyAttack(Transform ownerTransform, EnemyAttackStats stats)
        : base(ownerTransform, stats) { }

    protected override void BeginAttack(AttackableTarget target)
    {
        if (target != null && target.IsAvailable)
            target.TakeDamage(stats.attackDamage);
    }
}
