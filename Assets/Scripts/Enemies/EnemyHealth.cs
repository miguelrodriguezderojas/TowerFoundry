using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class EnemyHealth
{
    private Enemy enemy;
    
    private float currentHealth;
    public float CurrentHealth => currentHealth;

    private float maxHealth;
    public float MaxHealth => maxHealth;

    public bool IsAlive => currentHealth > 0f;

    public event Action OnHpModified;
    public event Action OnDied;

    public EnemyHealth(Enemy enemy)
    {
        this.enemy = enemy;

        this.maxHealth = enemy.EnemyDefinition.maxHealth;

        OnHpModified?.Invoke();

        Reset();
    }

    public void Reset()
    {
        currentHealth = maxHealth;
        OnHpModified?.Invoke();
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive || amount <= 0f) 
            return;

        currentHealth -= amount;

        OnHpModified?.Invoke();

        if (currentHealth <= 0f) 
            Die();
    }

    private void Die()
    {
        currentHealth = 0f;

        OnDied?.Invoke();
    }
}
