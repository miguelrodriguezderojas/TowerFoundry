using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretManager : MonoBehaviour
{
    public static TurretManager Instance;
    public event System.Action OnUnlockAvailabilityChanged;

    private List<Turret> turrets = new List<Turret>();

    [Header("Tier Weights")]
    [SerializeField] private float tier1Weight = 60f;
    [SerializeField] private float tier2Weight = 30f;
    [SerializeField] private float tier3Weight = 10f;

    [Header("Tier Requirements")]
    [SerializeField] private int tier2RequiredTier1Unlocked = 8;
    [SerializeField] private int tier3RequiredTier2Unlocked = 4;

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterTurret(Turret turret)
    {
        if (turret == null || turrets.Contains(turret)) return;
        turrets.Add(turret);
        turret.OnUnlockStateChanged += NotifyAvailabilityChanged;
        NotifyAvailabilityChanged();
    }

    public void UnregisterTurret(Turret turret)
    {
        if (!turrets.Remove(turret)) return;
        turret.OnUnlockStateChanged -= NotifyAvailabilityChanged;
        NotifyAvailabilityChanged();
    }

    private void NotifyAvailabilityChanged() => OnUnlockAvailabilityChanged?.Invoke();

    private void OnDestroy()
    {
        foreach (var turret in turrets)
            if (turret != null) turret.OnUnlockStateChanged -= NotifyAvailabilityChanged;
        if (Instance == this) Instance = null;
    }

    /// <summary>All eligible slots; querying neither reserves nor unlocks a turret.</summary>
    public List<Turret> GetAvailableBlockedTurrets()
    {
        var tiers = GetAvailableTiers();
        return turrets.Where(x => x != null && x.turretDefinition != null && !x.IsUnlocked && tiers.Contains(x.Tier)).ToList();
    }

    public bool TryUnlockTurret(Turret turret)
    {
        if (!GetAvailableBlockedTurrets().Contains(turret)) return false;
        turret.SetTurretStatus(TurretStatus.Available);
        return true;
    }

    /// <summary>
    /// Devuelve una torreta bloqueada válida para ofrecer como desbloqueo.
    /// Devuelve null si no existe ninguna disponible.
    /// </summary>
    public Turret GetRandomBlockedTurret()
    {
        return SelectBlockedTurret(GetAvailableBlockedTurrets());
    }

    /// <summary>Applies the same tier weights to a subset, allowing sampling without replacement.</summary>
    public Turret SelectBlockedTurret(IReadOnlyList<Turret> options)
    {
        var available = GetAvailableBlockedTurrets();
        var candidates = options.Where(x => available.Contains(x)).Distinct().ToList();
        if (candidates.Count == 0) return null;
        var tiers = candidates.Select(x => x.Tier).Distinct().OrderBy(x => x).ToList();
        int tier = GetWeightedRandomTier(tiers);
        candidates = candidates.Where(x => x.Tier == tier).ToList();
        return candidates[Random.Range(0, candidates.Count)];
    }

    private List<int> GetAvailableTiers()
    {
        List<int> availableTiers = new();

        int tier1Unlocked = GetUnlockedCount(1);
        int tier2Unlocked = GetUnlockedCount(2);

        // Tier 1 siempre puede aparecer mientras queden bloqueadas.
        if (HasBlockedTurrets(1))
            availableTiers.Add(1);

        // Tier 2 requiere 8 Tier 1 desbloqueadas.
        if (tier1Unlocked >= tier2RequiredTier1Unlocked &&
            HasBlockedTurrets(2))
        {
            availableTiers.Add(2);
        }

        // Tier 3 requiere 4 Tier 2 desbloqueadas.
        if (tier2Unlocked >= tier3RequiredTier2Unlocked &&
            HasBlockedTurrets(3))
        {
            availableTiers.Add(3);
        }

        return availableTiers;
    }

    private int GetWeightedRandomTier(List<int> availableTiers)
    {
        float totalWeight = 0f;

        foreach (int tier in availableTiers)
            totalWeight += GetTierWeight(tier);

        if (totalWeight <= 0f) return availableTiers[Random.Range(0, availableTiers.Count)];

        float random = Random.Range(0f, totalWeight);

        float accumulatedWeight = 0f;

        foreach (int tier in availableTiers)
        {
            accumulatedWeight += GetTierWeight(tier);

            if (random < accumulatedWeight)
                return tier;
        }

        return availableTiers.Last(tier => GetTierWeight(tier) > 0f);
    }

    private float GetTierWeight(int tier)
    {
        return tier switch
        {
            1 => Mathf.Max(0f, tier1Weight),
            2 => Mathf.Max(0f, tier2Weight),
            3 => Mathf.Max(0f, tier3Weight),
            _ => 0f
        };
    }

    private int GetUnlockedCount(int tier)
    {
        return turrets.Count(x => x != null && x.turretDefinition != null && x.Tier == tier && x.IsUnlocked);
    }

    private bool HasBlockedTurrets(int tier)
    {
        return turrets.Any(x => x != null && x.turretDefinition != null && x.Tier == tier && !x.IsUnlocked);
    }

}
