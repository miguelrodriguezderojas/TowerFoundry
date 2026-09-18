using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class WeaponTechTreeManager : MonoBehaviour, IGameSystem
{
    public static WeaponTechTreeManager Instance { get; private set; }
    public static event Action OnInstanceChanged;
    public event Action<WeaponTechTreeItemDefinition> OnWeaponUnlocked;
    public event Action OnTreeConfigured;
    public bool IsInitialized { get; private set; }

    [SerializeField] private WeaponTechTreeDefinition techTreeDefinition;

    private WeaponTechTreeProgress progress = new();

    public WeaponTechTreeDefinition Definition => techTreeDefinition;
    public IReadOnlyList<WeaponTechTreeItemDefinition> Items => progress.Items;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        OnInstanceChanged?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            OnInstanceChanged?.Invoke();
        }
    }

    public Task Initialize()
    {
        Configure(techTreeDefinition);
        return Task.CompletedTask;
    }

    public Task InitializeWorld() => Task.CompletedTask;
    public Task StartGame() => Task.CompletedTask;

    /// <summary>Registers a tree with fresh, locked progress. Invalid configuration preserves existing progress.</summary>
    public bool Configure(WeaponTechTreeDefinition definition)
    {
        if (!WeaponTechTreeProgress.TryCreate(definition != null ? definition.Items : null,
                out var configuredProgress, out var error))
        {
            Debug.LogError("Invalid WeaponTechTreeDefinition: " + error, this);
            return false;
        }

        techTreeDefinition = definition;
        progress = configuredProgress;
        IsInitialized = true;
        OnTreeConfigured?.Invoke();
        return true;
    }

    public WeaponTechTreeItemState GetItemState(WeaponTechTreeItemDefinition item) => progress.GetState(item);
    public bool IsUnlocked(WeaponTechTreeItemDefinition item) => progress.IsUnlocked(item);
    public bool MeetsRequirements(WeaponTechTreeItemDefinition item) => progress.MeetsRequirements(item);
    public List<WeaponTechTreeItemDefinition> GetMissingPrerequisites(WeaponTechTreeItemDefinition item) =>
        progress.GetMissingPrerequisites(item);

    public bool TryGetItem(HandWeaponDefinition weapon, out WeaponTechTreeItemDefinition item) =>
        progress.TryGetItem(weapon, out item);

    /// <summary>Weapons absent from the configured tree remain locked.</summary>
    public bool IsWeaponUnlocked(HandWeaponDefinition weapon) =>
        TryGetItem(weapon, out var item) && IsUnlocked(item);

    /// <summary>Returns true only when a registered, available node becomes unlocked.</summary>
    public bool Unlock(WeaponTechTreeItemDefinition item)
    {
        if (!progress.Unlock(item)) return false;
        OnWeaponUnlocked?.Invoke(item);
        return true;
    }

    public List<WeaponTechTreeItemDefinition> GetAvailableLockedWeapons() => progress.GetAvailableLockedWeapons();

    /// <summary>Selects an available locked node without unlocking or reserving it.</summary>
    public WeaponTechTreeItemDefinition GetRandomAvailableLockedWeapon()
    {
        var candidates = GetAvailableLockedWeapons();
        return candidates.Count == 0 ? null : candidates[UnityEngine.Random.Range(0, candidates.Count)];
    }
}
