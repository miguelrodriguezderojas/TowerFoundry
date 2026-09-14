using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretManager : MonoBehaviour
{
    public static TurretManager Instance;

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
        turrets.Add(turret);
    }

    /// <summary>
    /// Devuelve una torreta bloqueada válida para ofrecer como desbloqueo.
    /// Devuelve null si no existe ninguna disponible.
    /// </summary>
    public Turret GetRandomBlockedTurret()
    {
        List<int> availableTiers = GetAvailableTiers();

        if (availableTiers.Count == 0)
            return null;

        int selectedTier = GetWeightedRandomTier(availableTiers);

        List<Turret> candidates = GetBlockedTurretsByTier(selectedTier);

        if (candidates.Count == 0)
            return null;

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

        float random = Random.Range(0f, totalWeight);

        float accumulatedWeight = 0f;

        foreach (int tier in availableTiers)
        {
            accumulatedWeight += GetTierWeight(tier);

            if (random <= accumulatedWeight)
                return tier;
        }

        return availableTiers[availableTiers.Count - 1];
    }

    private float GetTierWeight(int tier)
    {
        return tier switch
        {
            1 => tier1Weight,
            2 => tier2Weight,
            3 => tier3Weight,
            _ => 0f
        };
    }

    private int GetUnlockedCount(int tier)
    {
        return turrets.Count(x => x.Tier == tier && x.IsUnlocked);
    }

    private bool HasBlockedTurrets(int tier)
    {
        return turrets.Any(x => x.Tier == tier && !x.IsUnlocked);
    }

    private List<Turret> GetBlockedTurretsByTier(int tier)
    {
        return turrets.Where(x => x.Tier == tier && !x.IsUnlocked).ToList(); ;
    }
}
