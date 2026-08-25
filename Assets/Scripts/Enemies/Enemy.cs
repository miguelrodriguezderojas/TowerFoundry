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

    public void Initialize(EnemyDefinition definition)
    {
        this.definition = definition;

        currentHealth = definition.maxHealth;

        OnHpModified?.Invoke();

        NavMeshAgent agent = GetComponent<NavMeshAgent>();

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
        gameObject.SetActive(false);
    }

    public Vector3 GetInterceptPosition(Vector3 shooterPosition, float projectileSpeed, bool aimFloor)
    {
        return Vector3.zero;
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
