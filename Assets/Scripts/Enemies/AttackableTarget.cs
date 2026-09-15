using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

public class AttackableTarget : MonoBehaviour, IDamageable
{
    [Header("TARGET")]
    [SerializeField]
    private SpawnDirection direction;

    [SerializeField]
    private int tier;

    [SerializeField]
    private Collider attackArea;

    [SerializeField]
    private List<DestroyableTarget> destroyableTargets;

    [Header("STATE")]
    [SerializeField]
    private bool startsUnlocked = false;

    [SerializeField]
    private float maxHealth = 30f;

    [Tooltip("Include this structure in base-wide repairs.")]
    [SerializeField] private bool belongsToBase = true;

    [Header("UNLOCKS")]
    [SerializeField]
    private List<AttackableTarget> unlockOnDestroyed = new();

    [SerializeField]
    private float currentHealth;

    public SpawnDirection Direction => direction;
    public int Tier => tier;
    public bool BelongsToBase => belongsToBase;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public bool IsAlive => currentHealth > 0f;

    public bool IsUnlocked { get; private set; }

    public bool IsAvailable =>
        IsAlive && IsUnlocked;

    public event Action<AttackableTarget> OnDestroyed;

    private void Awake()
    {
        currentHealth = maxHealth;
        IsUnlocked = startsUnlocked;
    }

    public void Start()
    {
        AttackableTargetManager.Instance?.Register(this);
    }

    private void OnEnable() => AttackableTargetManager.Instance?.Register(this);

    private void OnDisable()
    {
        AttackableTargetManager.Instance?.Unregister(this);
    }

    public Vector3 GetAttackPosition(Vector3 attackerPosition)
    {
        Vector3 closestPoint = attackArea.ClosestPoint(attackerPosition);

        if (NavMesh.SamplePosition(
            closestPoint,
            out NavMeshHit hit,
            2f,
            NavMesh.AllAreas))
        {
            return hit.position;
        }

        return closestPoint;
    }

    public void Unlock()
    {
        if (IsUnlocked)
            return;

        IsUnlocked = true;

        AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);
    }

    public void TakeDamage(float damage)
    {
        if (!IsAlive || damage <= 0f)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0f)
            Die();
    }

    public float Repair(float amount)
    {
        if (!IsAlive || amount <= 0f || float.IsNaN(amount)) return 0f;
        float previous = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        if (currentHealth != previous) AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);
        return currentHealth - previous;
    }

    public void RestoreToFullHealth() => Repair(maxHealth);

    private void Die()
    {
        currentHealth = 0f;

        foreach (AttackableTarget target in unlockOnDestroyed)
        {
            if (target != null)
                target.Unlock();
        }

        OnDestroyed?.Invoke(this);

        AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);

        foreach(DestroyableTarget target in destroyableTargets)
        {
            target.Destroy();
        }
    }
}
