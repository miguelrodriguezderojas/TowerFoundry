using UnityEngine;

public sealed class MeleeEnemyAttack : EnemyAttack
{
    public MeleeEnemyAttack(EnemyCombat enemyCombat) : base(enemyCombat)
    {
        
    }

    public override void PerformAttack(AttackableTarget target)
    {
        if (target == null)
            return;

        if (!target.IsAttackable)
            return;

        target.TakeDamage(Stats.attackDamage);
    }
}
