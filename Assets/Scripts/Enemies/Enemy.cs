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

    private EnemyPathFollower pathFollower;

    private readonly List<DamageOverTime> damageOverTimeEffects = new();

    public event Action OnHpModified;

    private void Awake()
    {
        pathFollower = new EnemyPathFollower();
    }

    public void Initialize(EnemyDefinition definition, PathDefinition path)
    {
        this.definition = definition;

        currentHealth = definition.maxHealth;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        pathFollower.Initialize(path, this.definition.moveSpeed, agent);

        EnemyManager.Instance.Register(this);
    }

    private void Update()
    {
        pathFollower?.Tick();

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
        pathFollower.StopMovement(time);
    }

    public void SlowMovement(float amount, float time)
    {
        pathFollower.SlowMovement(amount, time);
    }

    public void TakeDamageOverTime(DamageOverTime dot)
    {
        damageOverTimeEffects.Add(dot);
    }

    private void Die()
    {
        EnemyManager.Instance.Unregister(this);
        screwsSpawner.Spawn(transform.position, definition.screwsReward);
        gameObject.SetActive(false);
    }

    public Vector3 GetInterceptPosition(Vector3 shooterPosition, float projectileSpeed, bool aimFloor)
    {
        // Diferencia de altura entre el centro del enemigo y el punto al que queremos apuntar.
        float aimYOffset = aimOrigin.position.y - transform.position.y;

        float flightTime = Vector3.Distance(shooterPosition, aimOrigin.position) / projectileSpeed;

        // Refinamos dos veces
        for (int i = 0; i < 2; i++)
        {
            float futureDistance = pathFollower.DistanceTravelled + pathFollower.CurrentSpeed * flightTime;

            Vector3 futurePosition = pathFollower.Path.GetPositionAtDistance(futureDistance);

            // Algunas armas prefieren disparar al suelo
            if(!aimFloor)
                futurePosition.y += aimYOffset;

            flightTime = Vector3.Distance(shooterPosition, futurePosition) / projectileSpeed;
        }

        float finalDistance = pathFollower.DistanceTravelled + pathFollower.CurrentSpeed * flightTime;

        Vector3 interceptPosition = pathFollower.Path.GetPositionAtDistance(finalDistance);

        // Algunas armas prefieren disparar al suelo
        if (!aimFloor)
            interceptPosition.y += aimYOffset;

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
