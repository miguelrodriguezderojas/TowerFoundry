using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class WeaponTechTreeManager : MonoBehaviour, IGameSystem
{
    public static WeaponTechTreeManager Instance { get; private set; }

    [SerializeField] private WeaponTechTreeDefinition techTreeDefinition;

    private WeaponTechTreeProgress progress = new();

    public WeaponTechTreeDefinition Definition => techTreeDefinition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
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
        return true;
    }

    public WeaponTechTreeItemState GetItemState(WeaponTechTreeItemDefinition item) => progress.GetState(item);
    public bool IsUnlocked(WeaponTechTreeItemDefinition item) => progress.IsUnlocked(item);
    public bool MeetsRequirements(WeaponTechTreeItemDefinition item) => progress.MeetsRequirements(item);

    /// <summary>Returns true only when a registered, available node becomes unlocked.</summary>
    public bool Unlock(WeaponTechTreeItemDefinition item) => progress.Unlock(item);

    public List<WeaponTechTreeItemDefinition> GetAvailableLockedWeapons() => progress.GetAvailableLockedWeapons();

    /// <summary>Selects an available locked node without unlocking or reserving it.</summary>
    public WeaponTechTreeItemDefinition GetRandomAvailableLockedWeapon()
    {
        var candidates = GetAvailableLockedWeapons();
        return candidates.Count == 0 ? null : candidates[Random.Range(0, candidates.Count)];
    }
}
