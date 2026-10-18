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

    public event Action<AttackableTarget> OnTargetAcquired;

    private bool attacking = false;

    public bool CanAttack = true;

    public EnemyCombat(Enemy enemy)
    {
        this.enemy = enemy;

        stats = enemy.EnemyDefinition.attackStats;

        currentTarget = null;

        nextAttackTimer = 0f;

        enemyAttack = new MeleeEnemyAttack(this);
    }

    public void Tick()
    {
        if(currentTarget == null)
        {
            FindTarget();
        }

        if (attacking)
            return;

        if (nextAttackTimer <= Time.time)
        {  
            CanAttack = true;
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
        attacking = false;
    }

    public void StartAttack()
    {
        attacking = true;
        CanAttack = false;
    }
}