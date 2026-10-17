using System;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyCombat
{
    private Enemy enemy;

    private EnemyAttackStats stats;

    public EnemyAttackStats Stats => stats;

    private EnemyAttack enemyAttack;

    private AttackableTarget currentTarget;

    public AttackableTarget CurrentTarget => currentTarget;

    private float nextAttackTimer;

    public event Action OnAttackStarted;

    public event Action<AttackableTarget> OnTargetAcquired;

    public EnemyCombat(Enemy enemy)
    {
        this.enemy = enemy;

        stats = enemy.EnemyDefinition.attackStats;

        currentTarget = null;

        nextAttackTimer = 0f;

        enemyAttack = new MeleeEnemyAttack(this);

        enemyAttack.OnAttackStarted += HandleOnAttackStarted;
    }

    public void Reset()
    {
        enemyAttack.OnAttackStarted -= HandleOnAttackStarted;
    }

    public void Tick()
    {
        if (currentTarget == null || !currentTarget.IsAttackable)
            FindTarget();

        if (currentTarget == null)
            return;

        if(nextAttackTimer >= Time.time)
        {
            if (!enemy.IsInRange())
                return;

            enemyAttack.StartAttack(); 
        }
    }

    public void FindTarget()
    {
        AttackableTarget target = AttackableTargetManager.Instance.GetTarget(enemy.SpawnDirection);

        SetTarget(target);
    }

    private void SetTarget(AttackableTarget target)
    {
        if (currentTarget == target)
            return;

        currentTarget = target;

        OnTargetAcquired?.Invoke(currentTarget);
    }

    public void PerformAttack()
    {
        enemyAttack.PerformAttack(currentTarget);
    }

    public void FinishAttack()
    {
        nextAttackTimer = Time.time + stats.attackCooldown;
    }

    

    private void HandleOnAttackStarted()
    {
        OnAttackStarted?.Invoke();
    }
}