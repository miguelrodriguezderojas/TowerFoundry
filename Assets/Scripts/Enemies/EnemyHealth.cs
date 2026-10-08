using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class EnemyHealth
{
    private readonly Enemy owner;
    private readonly EnemyDefinition definition;
    private readonly EnemyManager enemyManager;
    private readonly GearSpawner gearSpawner;
    private readonly GameObject deathParticlesPrefab;
    private readonly Transform deathParticlesOrigin;
    private float currentHealth;
    private bool dead;

    public float CurrentHealth => currentHealth;
    public bool IsAlive => !dead && currentHealth > 0f && owner != null && owner.gameObject.activeInHierarchy;
    public event Action OnHpModified;
    public event Action OnDied;

    public EnemyHealth(Enemy owner, EnemyDefinition definition, EnemyManager enemyManager,
        GearSpawner gearSpawner, GameObject deathParticlesPrefab, Transform deathParticlesOrigin)
    {
        this.owner = owner;
        this.definition = definition;
        this.enemyManager = enemyManager;
        this.gearSpawner = gearSpawner;
        this.deathParticlesPrefab = deathParticlesPrefab;
        this.deathParticlesOrigin = deathParticlesOrigin;
        Reset();
    }

    public void Reset()
    {
        dead = false;
        currentHealth = definition.maxHealth;
        OnHpModified?.Invoke();
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        currentHealth -= amount;
        OnHpModified?.Invoke();
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        if (dead) return;
        dead = true;
        currentHealth = 0f;
        enemyManager?.Unregister(owner);
        gearSpawner?.Spawn(owner.transform.position, definition.gearsReward);

        if (deathParticlesPrefab != null && deathParticlesOrigin != null)
        {
            ParticleEffectPool.Play(deathParticlesPrefab, deathParticlesOrigin.position,
                deathParticlesOrigin.rotation, deathParticlesOrigin.localScale);
        }

        OnDied?.Invoke();
        owner.Despawn();
    }
}
