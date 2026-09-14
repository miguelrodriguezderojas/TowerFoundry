using UnityEngine;

public abstract class EnemyAttack
{
    protected readonly Transform ownerTransform;
    protected readonly EnemyAttackStats stats;
    public float AttackRange => Mathf.Max(0f, stats.attackRange);
    public virtual float MinimumAttackRange => 0f;
    private Enemy enemy;

    protected EnemyAttack(Transform ownerTransform, EnemyAttackStats stats)
    {
        this.ownerTransform = ownerTransform;
        this.stats = stats;
    }

    public bool IsInRange(AttackableTarget target)
    {
        if (target == null || !target.IsAvailable) return false;
        Vector3 offset = enemy.AttackPoint - ownerTransform.position;
        offset.y = 0f;
        float distance = offset.magnitude;
        return distance <= AttackRange && distance >= MinimumAttackRange;
    }

    public void Attack(AttackableTarget target)
    {
        if (target == null ||
            !target.IsAvailable ||
            !IsInRange(target))
            return;

        BeginAttack(target);
    }

    public virtual void Cancel() {}
    protected abstract void BeginAttack(AttackableTarget target);

    public void SetEnemy(Enemy enemy)
    {
        this.enemy = enemy;
    }
}

public enum EnemyAttackType
{
    Melee, 
    Ranged
}