using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{
    private EnemyMovement enemyMovement;

    private EnemyHealth health;

    private EnemyCombat enemyCombat;

    private EnemyAnimator enemyAnimator;

    private EnemySlowVisuals slowVisuals;

    private EnemyPool pool;

    public AttackableTarget CurrentTarget => enemyCombat.CurrentTarget;

    public float CurrentHealth => health.CurrentHealth;

    public bool IsAlive => health.IsAlive;

    private EnemyState state;

    public EnemyState State => state;

    public SpawnDirection SpawnDirection => enemyMovement.SpawnDirection;

    public float enemySpeedMagnitud => enemyMovement.Velocity.magnitude;

    [Header("Settings")]

    [SerializeField]
    private Transform aimOrigin;

    public Transform AimOrigin => aimOrigin;

    private EnemyDefinition enemyDefinition;

    public EnemyDefinition EnemyDefinition => enemyDefinition;

    [Header("Movement")]

    [SerializeField]
    private NavMeshAgent agent;

    public NavMeshAgent Agent => agent;

    [Header("Animator")]

    [SerializeField]
    private Animator animator;

    public Animator Animator => animator;

    [SerializeField]
    private float runAnimationSpeed = 1f;

    public float RunAnimationSpeed => runAnimationSpeed;

    [Header("Gear Spawner")]

    [SerializeField]
    private GearSpawner gearSpawner;

    [Header("Death VFX")]

    [SerializeField]
    private PoolableParticleSystem enemyDeathVfx;

    public PoolableParticleSystem EnemyDeathVfx => enemyDeathVfx;

    [SerializeField]
    private Transform deathParticlesOrigin;

    public Transform DeathParticlesOrigin => deathParticlesOrigin;

    public event Action OnHpModified;
    public event Action OnDead;

    public void Initialize(EnemyDefinition enemyDefinition, SpawnDirection spawnDirection)
    {
        this.enemyDefinition = enemyDefinition;

        enemyMovement = new EnemyMovement(this, spawnDirection);

        if (slowVisuals == null)
        {
            slowVisuals = GetComponent<EnemySlowVisuals>();
            if (slowVisuals == null) slowVisuals = gameObject.AddComponent<EnemySlowVisuals>();
        }
        slowVisuals.Bind(enemyMovement);

        enemyCombat = new EnemyCombat(this);

        health = new EnemyHealth(this);

        enemyAnimator = new EnemyAnimator(this);

        enemyCombat.OnTargetAcquired += HandleTargetAcquired;
   
        health.OnHpModified += HandleHealthModified;
        
        health.OnDied += HandleDeath;

        AttackableTargetManager.Instance.OnTargetsUpdates += HandleTargetsUpdates;
        
        OnHpModified?.Invoke();

        state = EnemyState.Idle;
        gameObject.SetActive(true);

        EnemyManager.Instance?.Register(this);
    }

    private void Update()
    {
        if (!IsAlive)
            return;

        enemyCombat.Tick();

        enemyMovement.Tick();

        enemyAnimator.Tick();

        switch (State)
        {
            case EnemyState.Moving:
                UpdateMoving();
                break;

            case EnemyState.Idle:
                UpdateIdle();
                break;
        } 
    }

    #region Move

    private void EnterMoving()
    {
        if (state == EnemyState.Moving)
            return;

        state = EnemyState.Moving;

        if(enemyMovement.CurrentDestination != Vector3.zero)
        {
            enemyMovement.SetDestination(enemyCombat.CurrentTarget.GetAttackPosition(transform.position));
        }

        enemyAnimator.StartMoveAnimation();
    }

    private void UpdateMoving()
    {
        if(enemyMovement.CurrentDestination == null)
        {
            EnterIdle();
            return;
        }

        if (IsInRange())
        {
            EnterIdle();
        }
    }

    #endregion

    #region Attack
    private void EnterAttack()
    {
        state = EnemyState.Attacking;

        enemyCombat.StartAttack();

        enemyAnimator.StartAttackAnimation();
    }

    //Enemy combat callback
    private void HandleOnAttackStarted()
    {
        state = EnemyState.Attacking;

        enemyAnimator.StartAttackAnimation();
    }

    //Animation callback
    public void HandlePerformAttack()
    {
        enemyCombat.PerformAttack();
    }

    //Animation callback
    public void HandleFinishAttack()
    {
        enemyCombat.FinishAttack();

        state = EnemyState.Idle;
    }

    #endregion

    #region Idle

    private void EnterIdle()
    {
        state = EnemyState.Idle;

        enemyMovement.Stop();

        enemyAnimator.StartIdleAnimation();
    }

    private void UpdateIdle()
    {
        if (!IsInRange())
        {
            EnterMoving();
            return;
        }

        if (enemyCombat.CanAttack)
        {
            EnterAttack();
        }
    }

    #endregion

    public void TakeDamage(float amount) => health?.TakeDamage(amount);
    public void SlowMovement(MovementSlow slow)
    {
        enemyMovement.AddSlowMovement(slow);
    }
    public void TakeDoTDamage(float damage, float time)
    {
        return;
    }

    private void HandleTargetsUpdates()
    {
        enemyCombat.FindTarget();
    }

    private void HandleHealthModified()
    {
        OnHpModified?.Invoke();
    }

    public void SetPool(EnemyPool value) => pool = value;

    public void Despawn()
    {
        if (pool != null) pool.ReturnEnemy(this);
        else ResetForPool();
    }

    public void ResetForPool()
    {
        slowVisuals?.ResetForPool();
        state = EnemyState.Idle;
        EnemyManager.Instance?.Unregister(this);
        gameObject.SetActive(false);
    }

    public bool IsInRange()
    {
        if (enemyMovement.CurrentDestination == Vector3.zero)
            return false;

        Vector3 offset = enemyMovement.CurrentDestination - transform.position;

        offset.y = 0f;

        float distance = offset.magnitude;

        return distance <= EnemyDefinition.attackStats.attackRange;
    }

    private void HandleTargetAcquired(AttackableTarget target)
    {
        enemyMovement.SetDestination(target.GetAttackPosition(transform.position));
    }

    private void HandleDeath()
    {
        EnemyManager.Instance.Unregister(this);

        gearSpawner?.Spawn(transform.position, EnemyDefinition.gearsReward);

        AttackableTargetManager.Instance.OnTargetsUpdates -= HandleTargetsUpdates;

        enemyAnimator.PlayDeathVfx();

        OnDead?.Invoke();

        Despawn();
    }

    public Vector3 GetInterceptPosition(Vector3 shooterPosition, float projectileSpeed, bool aimFloor)
    {
        return enemyMovement.GetInterceptPosition(shooterPosition, projectileSpeed, aimFloor);
    }
}

public enum EnemyState { Moving, Attacking, Idle }
