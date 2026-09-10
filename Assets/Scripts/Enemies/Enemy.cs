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
    private EnemyMovement movement;
    private EnemyHealth health;
    private EnemyAttack attack;
    public event Action OnHpModified;

    [SerializeField]
    private Animator animator;

    private float idleTimer;

    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private static readonly int MovingHash = Animator.StringToHash("Moving");

    private static readonly int FinishAttackHash = Animator.StringToHash("FinishAttack");

    public void Initialize(EnemyDefinition definition, SpawnDirection spawnDirection)
    {
        this.definition = definition;
        this.spawnDirection = spawnDirection;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = definition.moveSpeed;
        movement = new EnemyMovement(agent, definition);
        health = new EnemyHealth(this, definition, EnemyManager.Instance, gearSpawner, deathParticlesPrefab, deathParticlesOrigin);
        attack = Create(definition.attackType, transform, definition.attackStats);
        health.OnHpModified += HandleHealthModified;
        health.OnDied += HandleDied;
        if (AttackableTargetManager.Instance != null) AttackableTargetManager.Instance.OnTargetsChanged += HandleTargetsChanged;
        State = EnemyState.Moving;
        FindTarget();
        OnHpModified?.Invoke();
        EnemyManager.Instance?.Register(this);
    }

    private void Update()
    {
        if (health == null)
            return;

        health.Update(Time.deltaTime);

        if (!health.IsAlive)
            return;

        movement.Update(Time.time);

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

            case EnemyState.Attacking:
                UpdateAttacking();
                break;

            case EnemyState.Idle:
                UpdateIdle();
                break;
        }
    }

    private void UpdateMoving()
    {
        if (!attack.IsInRange(currentTarget))
        {
            movement.SetDestination(
                currentTarget.AttackPoint.position);

            return;
        }

        movement.Stop();

        StartAttack();
    }

    private void StartAttack()
    {
        State = EnemyState.Attacking;

        movement.Stop();

        animator.SetTrigger(AttackHash);
    }

    public void AttackHit()
    {
        if (State != EnemyState.Attacking)
            return;

        if (movement.IsStunned)
            return;

        if (currentTarget == null ||
            !currentTarget.IsAvailable)
            return;

        attack.Attack(currentTarget);
    }

    public void AttackFinished()
    {
        if (State != EnemyState.Attacking)
            return;

        State = EnemyState.Idle;

        idleTimer = GetAttackCooldown();

        animator.SetTrigger(FinishAttackHash);
    }

    private float GetAttackCooldown()
    {
        if (definition.attackStats.attackCooldown <= 0f)
            return float.PositiveInfinity;

        return 1f /
            definition.attackStats.attackCooldown;
    }

    private void UpdateIdle()
    {
        if (!attack.IsInRange(currentTarget))
        {
            State = EnemyState.Moving;

            movement.SetDestination(
                currentTarget.AttackPoint.position);

            return;
        }

        movement.Stop();

        idleTimer -= Time.deltaTime;

        if (idleTimer > 0f)
            return;

        StartAttack();
    }

    private void UpdateAttacking()
    {
        movement.Stop();

        if (currentTarget == null || !currentTarget.IsAvailable)
        {
            attack.Cancel();
            FindTarget();
            return;
        }
    }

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
        if (currentTarget == target && target != null && target.IsAvailable) return;
        currentTarget = target;
        attack?.Cancel();
        if (currentTarget == null) { State = EnemyState.Moving; movement?.Stop(); return; }
        State = EnemyState.Moving;
        movement?.SetDestination(currentTarget.AttackPoint.position);
        idleTimer = 0f;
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
        if (AttackableTargetManager.Instance != null) AttackableTargetManager.Instance.OnTargetsChanged -= HandleTargetsChanged;
        if (health != null) health.OnHpModified -= HandleHealthModified;
    }

    private void OnDisable()
    {
        if (AttackableTargetManager.Instance != null) AttackableTargetManager.Instance.OnTargetsChanged -= HandleTargetsChanged;
    }

    public EnemyAttack Create(EnemyAttackType type, Transform owner, EnemyAttackStats stats)
    {
        return type switch
        {
            EnemyAttackType.Melee =>
                new MeleeEnemyAttack(owner, stats),

            EnemyAttackType.Ranged =>
                new MeleeEnemyAttack(owner, stats),

            _ => throw new ArgumentOutOfRangeException()
        };
    }
}

public enum EnemyState { Moving, Attacking, Idle }
