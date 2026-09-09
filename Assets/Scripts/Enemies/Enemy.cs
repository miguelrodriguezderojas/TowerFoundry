using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    public Transform aimOrigin;

    [SerializeField]
    private float currentHealth = 100;

    public float CurrentHealth => currentHealth;
    public bool IsAlive => currentHealth > 0f && gameObject.activeInHierarchy;
    private readonly List<MovementSlow> slows = new();
    private float stunnedUntil;

    private struct MovementSlow
    {
        public float Amount;
        public float ExpiresAt;
    }

    [SerializeField]
    private GearSpawner screwsSpawner;

    [HideInInspector]
    public EnemyDefinition definition;

    private readonly List<DamageOverTime> damageOverTimeEffects = new();

    public event Action OnHpModified;

    private NavMeshAgent agent;

    public SpawnDirection spawnDirection { get; private set; }

    [SerializeField]
    private GameObject deathParticlesPrefab;

    [SerializeField]
    private Transform deathParticlesOrigin;

    public void Initialize(EnemyDefinition definition, Transform attackTransform, SpawnDirection spawnDirection)
    {
        this.definition = definition;        

        damageOverTimeEffects.Clear();
        slows.Clear();
        stunnedUntil = 0f;
        currentHealth = definition.maxHealth;

        this.spawnDirection = spawnDirection;

        OnHpModified?.Invoke();

        agent = GetComponent<NavMeshAgent>();

        agent.SetDestination(attackTransform.position);
        agent.speed = definition.moveSpeed;

        EnemyManager.Instance.Register(this);
    }

    private void Update()
    {
        UpdateDamageOverTime();
        if (IsAlive) UpdateMovementEffects();
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        currentHealth -= amount;

        OnHpModified?.Invoke();

        if (currentHealth <= 0)
            Die();
    }

    public void StopMovement(float time)
    {
        if (!IsAlive || time <= 0f) return;
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + time);
        UpdateMovementEffects();
    }

    public void SlowMovement(float amount, float time)
    {
        if (!IsAlive || amount <= 0f || time <= 0f) return;
        slows.Add(new MovementSlow { Amount = Mathf.Clamp01(amount), ExpiresAt = Time.time + time });
        UpdateMovementEffects();
    }

    private void UpdateMovementEffects()
    {
        if (agent == null || definition == null) return;
        float strongest = 0f;
        for (int i = slows.Count - 1; i >= 0; i--)
        {
            if (slows[i].ExpiresAt <= Time.time) slows.RemoveAt(i);
            else strongest = Mathf.Max(strongest, slows[i].Amount);
        }
        agent.speed = Time.time < stunnedUntil ? 0f : definition.moveSpeed * (1f - strongest);
    }

    private void OnDisable()
    {
        damageOverTimeEffects.Clear();
        slows.Clear();
        stunnedUntil = 0f;
    }

    public void TakeDamageOverTime(DamageOverTime dot)
    {
        if (IsAlive && dot.DamagePerSecond > 0f && dot.RemainingTime > 0f)
            damageOverTimeEffects.Add(dot);
    }

    private void Die()
    {
        EnemyManager.Instance.Unregister(this);
        screwsSpawner.Spawn(transform.position, definition.gearsReward);
        GameObject deathParticles = Instantiate(deathParticlesPrefab, deathParticlesOrigin.position, deathParticlesOrigin.rotation);
        deathParticles.transform.localScale = deathParticlesOrigin.localScale;
        gameObject.SetActive(false);
    }

    public Vector3 GetInterceptPosition(Vector3 shooterPosition, float projectileSpeed, bool aimFloor)
    {
        Vector3 targetPosition = aimOrigin.position;

        if (aimFloor)
        {
            targetPosition.y = transform.position.y;
        }

        Vector3 targetVelocity = agent.velocity;

        Vector3 toTarget = targetPosition - shooterPosition;

        float a = targetVelocity.sqrMagnitude - projectileSpeed * projectileSpeed;
        float b = 2f * Vector3.Dot(toTarget, targetVelocity);
        float c = toTarget.sqrMagnitude;

        float time;

        // El enemigo est� parado
        if (targetVelocity.sqrMagnitude < 0.001f)
        {
            return targetPosition;
        }

        // Caso pr�cticamente lineal
        if (Mathf.Abs(a) < 0.001f)
        {
            if (Mathf.Abs(b) < 0.001f)
                return targetPosition;

            time = -c / b;

            if (time < 0f)
                return targetPosition;
        }
        else
        {
            float discriminant = b * b - 4f * a * c;

            // El proyectil no puede interceptar al enemigo
            if (discriminant < 0f)
                return targetPosition;

            float sqrt = Mathf.Sqrt(discriminant);

            float t1 = (-b - sqrt) / (2f * a);
            float t2 = (-b + sqrt) / (2f * a);

            time = float.MaxValue;

            if (t1 > 0f)
                time = t1;

            if (t2 > 0f && t2 < time)
                time = t2;

            if (time == float.MaxValue)
                return targetPosition;
        }

        Vector3 interceptPosition =
            targetPosition + targetVelocity * time;

        if (aimFloor)
            interceptPosition.y = transform.position.y;

        return interceptPosition;
    }

    private void UpdateDamageOverTime()
    {
        float dt = Time.deltaTime;

        for (int i = damageOverTimeEffects.Count - 1; i >= 0; i--)
        {
            DamageOverTime effect = damageOverTimeEffects[i];

            TakeDamage(effect.DamagePerSecond * Mathf.Min(dt, effect.RemainingTime));
            if (!IsAlive) return;

            effect.RemainingTime -= dt;

            if (effect.RemainingTime <= 0f)
                damageOverTimeEffects.RemoveAt(i);
            else
                damageOverTimeEffects[i] = effect;
        }
    }
}
