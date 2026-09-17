using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AttackableTarget : MonoBehaviour, IDamageable
{
    [Header("Name")]
    [SerializeField]
    private string attackableName;

    [Header("TARGET")]
    [SerializeField]
    private SpawnDirection direction;

    [SerializeField]
    private int tier;

    [SerializeField]
    private Collider attackArea;

    [SerializeField]
    private List<DestroyableTarget> destroyableTargets = new();

    [Header("STATE")]
    [SerializeField]
    private bool startsUnlocked = false;

    [SerializeField]
    private float maxHealth = 30f;

    [Tooltip("Include this structure in base-wide repairs.")]
    [SerializeField]
    private bool belongsToBase = true;

    [SerializeField]
    private float currentHealth;

    [Header("UNLOCKS")]
    [SerializeField]
    private List<AttackableTarget> unlockOnDestroyed = new();


    public string AttackableName => attackableName;
    public SpawnDirection Direction => direction;
    public int Tier => tier;
    public bool BelongsToBase => belongsToBase;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public bool StartsUnlocked => startsUnlocked;

    public IReadOnlyList<AttackableTarget> UnlockOnDestroyed =>
        unlockOnDestroyed;

    public bool IsAlive => currentHealth > 0f;

    public bool IsUnlocked { get; private set; }

    public bool IsAvailable =>
        IsAlive &&
        IsUnlocked &&
        isActiveAndEnabled;

    public event Action<AttackableTarget> OnDestroyed;

    public event Action<float> OnDamaged;

    public event Action OnRepaired;

    [SerializeField]
    private bool IsMainTarget = false;

    private void Awake()
    {
        currentHealth = maxHealth;
        IsUnlocked = startsUnlocked;
    }

    private void Start()
    {
        AttackableTargetManager.Instance?.Register(this);

        AttackableTargetManager.Instance?.RecalculateUnlockStates();
    }

    private void OnEnable()
    {
        AttackableTargetManager.Instance?.Register(this);
    }

    private void OnDisable()
    {
        AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);
    }

    private void OnDestroy()
    {
        AttackableTargetManager.Instance?.Unregister(this);
    }

    public Vector3 GetAttackPosition(Vector3 attackerPosition)
    {
        if (attackArea == null)
            return transform.position;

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

    /// <summary>
    /// Cambia el estado de desbloqueo.
    /// Debe usarse principalmente desde AttackableTargetManager
    /// durante el recálculo de desbloqueos.
    /// </summary>
    public void SetUnlocked(bool unlocked)
    {
        if (IsUnlocked == unlocked)
            return;

        IsUnlocked = unlocked;

        AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);
    }

    public void Unlock()
    {
        SetUnlocked(true);
    }

    public void TakeDamage(float damage)
    {
        if (!IsAlive || damage <= 0f || float.IsNaN(damage))
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        OnDamaged?.Invoke(currentHealth);

        if (!IsAlive)
            Die();
    }

    public float Repair(float amount)
    {
        if (amount <= 0f || float.IsNaN(amount))
            return 0f;

        float previousHealth = currentHealth;
        bool wasDestroyed = !IsAlive;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        if (wasDestroyed && IsAlive)
        {
            RepairDestroyableTargets();

            // Al revivir este objetivo puede que otros objetivos
            // deban volver a bloquearse.
            AttackableTargetManager.Instance?.RecalculateUnlockStates();
        }

        if (!Mathf.Approximately(currentHealth, previousHealth))
        {
            AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);
        }

        OnRepaired?.Invoke();

        return currentHealth - previousHealth;
    }

    public void RestoreToFullHealth()
    {
        Repair(maxHealth);
    }

    private void Die()
    {
        currentHealth = 0f;

        DestroyVisualTargets();

        OnDestroyed?.Invoke(this);

        // Al destruirse puede desbloquear otros AttackableTargets.
        AttackableTargetManager.Instance?.RecalculateUnlockStates();

        AttackableTargetManager.Instance?.NotifyTargetStateChanged(this);

        if (IsMainTarget)
            GameManager.Instance.LoseGame();
    }

    private void DestroyVisualTargets()
    {
        if (destroyableTargets == null)
            return;

        foreach (DestroyableTarget target in destroyableTargets)
        {
            if (target != null)
                target.Destroy();
        }
    }

    private void RepairDestroyableTargets()
    {
        if (destroyableTargets == null)
            return;

        foreach (DestroyableTarget target in destroyableTargets)
        {
            if (target != null)
                target.Repair();
        }
    }
}