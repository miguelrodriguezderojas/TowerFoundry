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
    private readonly List<DamageOverTime> damageOverTimeEffects = new();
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
        damageOverTimeEffects.Clear();
        dead = false;
        currentHealth = definition.maxHealth;
        OnHpModified?.Invoke();
    }

    public void Update(float deltaTime)
    {
        if (!IsAlive) return;
        for (int i = damageOverTimeEffects.Count - 1; i >= 0; i--)
        {
            DamageOverTime effect = damageOverTimeEffects[i];
            TakeDamage(effect.DamagePerSecond * Mathf.Min(deltaTime, effect.RemainingTime));
            if (!IsAlive) return;
            effect.RemainingTime -= deltaTime;
            if (effect.RemainingTime <= 0f) damageOverTimeEffects.RemoveAt(i);
            else damageOverTimeEffects[i] = effect;
        }
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        currentHealth -= amount;
        OnHpModified?.Invoke();
        if (currentHealth <= 0f) Die();
    }

    public void TakeDamageOverTime(DamageOverTime effect)
    {
        if (IsAlive && effect.DamagePerSecond > 0f && effect.RemainingTime > 0f)
            damageOverTimeEffects.Add(effect);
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
            GameObject particles = UnityEngine.Object.Instantiate(
                deathParticlesPrefab, deathParticlesOrigin.position, deathParticlesOrigin.rotation);
            particles.transform.localScale = deathParticlesOrigin.localScale;
        }

        damageOverTimeEffects.Clear();
        OnDied?.Invoke();
        owner.gameObject.SetActive(false);
    }
}
