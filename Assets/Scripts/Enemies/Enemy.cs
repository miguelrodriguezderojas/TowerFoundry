using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour, IDamageable
{
    public Transform aimOrigin;
    [HideInInspector] public EnemyDefinition definition;
    public SpawnDirection spawnDirection { get; private set; }
    public AttackableTarget CurrentTarget => currentTarget;
    public float CurrentHealth => health == null ? 0f : health.CurrentHealth;
    public bool IsAlive => health != null && health.IsAlive;
    public EnemyState State { get; private set; }

    [SerializeField] private GearSpawner gearSpawner;
    [SerializeField] private GameObject deathParticlesPrefab;
    [SerializeField] private Transform deathParticlesOrigin;

    private NavMeshAgent agent;
    private AttackableTarget currentTarget;
    private Vector3 currentAttackPoint;
    public Vector3 AttackPoint => currentAttackPoint;
    private EnemyMovement movement;
    private EnemyHealth health;
    private EnemyAttack attack;
    private EnemyPool pool;
    private AttackableTargetManager targetManager;
    private bool spawned;
    public event Action OnHpModified;
    public event Action OnDead;

    [SerializeField]
    private Animator animator;

    private float attackTimer;

    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private static readonly int MoveHash = Animator.StringToHash("Move");

    private static readonly int StopHash = Animator.StringToHash("Stop");

    [SerializeField]
    private float runAnimationSpeed = 1f;

    private static readonly int MovementSpeedMultiplierHash = Animator.StringToHash("MovementSpeedMultiplier");

    private float nextLogicUpdate;
    private const float LogicInterval = 0.2f;

    public void Initialize(EnemyDefinition definition, SpawnDirection spawnDirection)
    {
        Cleanup();
        bool reuseState = this.definition == definition && health != null;
        this.definition = definition;

        this.spawnDirection = spawnDirection;

        agent = GetComponent<NavMeshAgent>();
        currentTarget = null;
        currentAttackPoint = Vector3.zero;
        attackTimer = 0f;
        nextLogicUpdate = 0f;
        State = EnemyState.Idle;
        gameObject.SetActive(true);
        
        agent.speed = definition.moveSpeed;
        
        if (reuseState) movement.Reset();
        else movement = new EnemyMovement(agent, definition);
        
        if (reuseState) health.Reset();
        else health = new EnemyHealth(this, definition, EnemyManager.Instance, gearSpawner, deathParticlesPrefab, deathParticlesOrigin);
        
        if (!reuseState) attack = Create(definition.attackType, transform, definition.attackStats);
        attack.SetEnemy(this);
        
        health.OnHpModified += HandleHealthModified;
        
        health.OnDied += HandleDied;
        
        targetManager = AttackableTargetManager.Instance;
        if (targetManager != null)
            targetManager.OnTargetsChanged += HandleTargetsChanged;

        State = EnemyState.Idle;
        movement.Stop();

        animator.Rebind();
        animator.Update(0f);
        animator.ResetTrigger(MoveHash);
        animator.ResetTrigger(AttackHash);
        animator.ResetTrigger(StopHash);

        OnHpModified?.Invoke();
        
        spawned = true;
        EnemyManager.Instance?.Register(this);
    }

    private void Update()
    {
        if (health == null)
            return;

        float deltaTime = Time.deltaTime;

        health.Update(deltaTime);

        if (!health.IsAlive)
            return;

        // Cosas que sí quieres suaves cada frame
        movement.Update(Time.time);

        if (attackTimer > 0f)
        {
            attackTimer -= deltaTime;

            if (attackTimer < 0f)
                attackTimer = 0f;
        }

        // IA/decisiones a menor frecuencia
        if (Time.time < nextLogicUpdate)
            return;

        nextLogicUpdate = Time.time + LogicInterval;

        if (currentTarget == null || !currentTarget.IsAvailable)
        {
            FindTarget();
            return;
        }

        switch (State)
        {
            case EnemyState.Moving:
                UpdateMoving();
                break;

            case EnemyState.Idle:
                UpdateIdle();
                break;

            case EnemyState.Attacking:
                break;
        }
    }

    #region Move

    private void EnterMoving()
    {
        State = EnemyState.Moving;

        if(currentAttackPoint != Vector3.zero)
        {
            movement.SetDestination(currentAttackPoint);
        }

        animator.ResetTrigger(StopHash);
        animator.ResetTrigger(AttackHash);

        animator.SetTrigger(MoveHash);
    }

    private void UpdateMoving()
    {
        if(currentTarget == null)
        {
            EnterIdle();
            return;
        }

        if (attack.IsInRange(currentTarget))
        {
            EnterIdle();
        }

        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        float realSpeed = agent.velocity.magnitude;

        float multiplier = runAnimationSpeed > 0f
            ? realSpeed * runAnimationSpeed
            : 1f;

        animator.SetFloat(
            MovementSpeedMultiplierHash,
            multiplier,
            0.1f,
            Time.deltaTime
        );
    }

    #endregion

    #region Attack

    private void StartAttack()
    {
        State = EnemyState.Attacking;

        animator.ResetTrigger(MoveHash);
        animator.ResetTrigger(StopHash);

        animator.SetTrigger(AttackHash);
    }

    public void AttackHit()
    {
        if (State != EnemyState.Attacking)
            return;

        if (movement.IsStunned)
            return;

        if (currentTarget == null || !currentTarget.IsAvailable)
            return;

        attack.Attack(currentTarget);
    }

    public void AttackFinished()
    {
        if (State != EnemyState.Attacking)
            return;

        EnterIdle();

        attackTimer = GetAttackCooldown();
    }

    private float GetAttackCooldown()
    {
        return definition.attackStats.attackCooldown;
    }

    #endregion

    #region Idle

    private void EnterIdle()
    {
        State = EnemyState.Idle;

        movement.Stop();

        animator.ResetTrigger(MoveHash);
        animator.ResetTrigger(AttackHash);

        animator.SetTrigger(StopHash);
    }

    private void UpdateIdle()
    {
        if (!attack.IsInRange(currentTarget))
        {
            EnterMoving();
        }
        else
        {
            if(attackTimer <= 0f)
            {
                StartAttack();
            }
        } 
    }

    #endregion

    public void TakeDamage(float amount) => health?.TakeDamage(amount);
    public void StopMovement(float time) => movement?.StopMovement(time);
    public void SlowMovement(float amount, float time) => movement?.SlowMovement(amount, time);
    public void TakeDamageOverTime(DamageOverTime dot) => health?.TakeDamageOverTime(dot);

    public Vector3 GetInterceptPosition(Vector3 shooterPosition, float projectileSpeed, bool aimFloor)
    {
        Vector3 targetPosition = aimOrigin != null ? aimOrigin.position : transform.position;
        if (aimFloor) targetPosition.y = transform.position.y;
        Vector3 targetVelocity = movement == null ? Vector3.zero : movement.Velocity;
        Vector3 toTarget = targetPosition - shooterPosition;
        float a = targetVelocity.sqrMagnitude - projectileSpeed * projectileSpeed;
        float b = 2f * Vector3.Dot(toTarget, targetVelocity);
        float c = toTarget.sqrMagnitude;
        if (targetVelocity.sqrMagnitude < 0.001f) return targetPosition;
        float time;
        if (Mathf.Abs(a) < 0.001f)
        {
            if (Mathf.Abs(b) < 0.001f) return targetPosition;
            time = -c / b;
            if (time < 0f) return targetPosition;
        }
        else
        {
            float discriminant = b * b - 4f * a * c;
            if (discriminant < 0f) return targetPosition;
            float sqrt = Mathf.Sqrt(discriminant);
            float t1 = (-b - sqrt) / (2f * a);
            float t2 = (-b + sqrt) / (2f * a);
            time = float.MaxValue;
            if (t1 > 0f) time = t1;
            if (t2 > 0f && t2 < time) time = t2;
            if (time == float.MaxValue) return targetPosition;
        }
        Vector3 intercept = targetPosition + targetVelocity * time;
        if (aimFloor) intercept.y = transform.position.y;
        return intercept;
    }

    private void FindTarget()
    {
        AttackableTarget target = AttackableTargetManager.Instance == null ? null : AttackableTargetManager.Instance.GetTarget(spawnDirection);
        SetTarget(target);
    }

    private void SetTarget(AttackableTarget target)
    {
        if (target == null)
            currentAttackPoint = Vector3.zero;

        if (currentTarget == target && target != null && target.IsAvailable)
            return;

        currentTarget = target;

        if (target == null)
        {
            currentAttackPoint = Vector3.zero;
        }
        else
        {
            currentAttackPoint = currentTarget.GetAttackPosition(transform.position);

            if (State == EnemyState.Moving)
                movement.SetDestination(currentAttackPoint);
        }
    }

    private void HandleTargetsChanged(SpawnDirection direction)
    {
        if (direction != spawnDirection && direction != SpawnDirection.Everything) return;
        if (currentTarget != null && currentTarget.IsAvailable) return;
        FindTarget();
    }

    private void HandleHealthModified() => OnHpModified?.Invoke();

    private void HandleDied()
    {
        attack?.Cancel();
        currentTarget = null;
        if (AttackableTargetManager.Instance != null) 
            AttackableTargetManager.Instance.OnTargetsChanged -= HandleTargetsChanged;
        if (health != null) 
            health.OnHpModified -= HandleHealthModified;

        NotifyDespawned();
    }

    private void OnDisable()
    {
        NotifyDespawned();
        Cleanup();
        EnemyManager.Instance?.Unregister(this);
        if (pool != null) pool.ReturnEnemy(this);
    }

    public void SetPool(EnemyPool value) => pool = value;

    public void Despawn()
    {
        if (pool != null) pool.ReturnEnemy(this);
        else ResetForPool();
    }

    public void ResetForPool()
    {
        NotifyDespawned();
        Cleanup();
        movement?.Stop();
        currentTarget = null;
        currentAttackPoint = Vector3.zero;
        attackTimer = 0f;
        nextLogicUpdate = 0f;
        State = EnemyState.Idle;
        EnemyManager.Instance?.Unregister(this);
        gameObject.SetActive(false);
    }

    private void NotifyDespawned()
    {
        if (!spawned) return;
        spawned = false;
        OnDead?.Invoke();
    }

    private void Cleanup()
    {
        attack?.Cancel();
        if (targetManager != null) targetManager.OnTargetsChanged -= HandleTargetsChanged;
        targetManager = null;
        if (health != null)
        {
            health.OnHpModified -= HandleHealthModified;
            health.OnDied -= HandleDied;
        }
    }

    public EnemyAttack Create(EnemyAttackType type, Transform owner, EnemyAttackStats stats)
    {
        return type switch
        {
            EnemyAttackType.Melee => new MeleeEnemyAttack(owner, stats),

            EnemyAttackType.Ranged => new MeleeEnemyAttack(owner, stats),

            _ => throw new ArgumentOutOfRangeException()
        };
    }
}

public enum EnemyState { Moving, Attacking, Idle }
