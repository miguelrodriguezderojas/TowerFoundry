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

    [SerializeField]
    private ScrewSpawner screwsSpawner;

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
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        OnHpModified?.Invoke();

        if (currentHealth <= 0)
            Die();
    }

    public void StopMovement(float time)
    {

    }

    public void SlowMovement(float amount, float time)
    {

    }

    public void TakeDamageOverTime(DamageOverTime dot)
    {
        damageOverTimeEffects.Add(dot);
    }

    private void Die()
    {
        EnemyManager.Instance.Unregister(this);
        screwsSpawner.Spawn(transform.position, definition.screwsReward);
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

        // El enemigo está parado
        if (targetVelocity.sqrMagnitude < 0.001f)
        {
            return targetPosition;
        }

        // Caso prácticamente lineal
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

            TakeDamage(effect.DamagePerSecond * dt);

            effect.RemainingTime -= dt;

            if (effect.RemainingTime <= 0f)
                damageOverTimeEffects.RemoveAt(i);
        }
    }
}
