using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

/// <summary>Session-owned offers. Lives on HordeManager, independently of console visibility.</summary>
public sealed class RoundRewardManager : MonoBehaviour
{
    [SerializeField, Min(1)] private int minimumCoins = 200;
    [SerializeField, Min(1)] private int maximumCoins = 500;
    [SerializeField] private ResearchUnlockManager research;
    [Tooltip("Optional definitions outside the tech trees. Locked tree definitions are always included.")]
    [SerializeField] private List<HandWeaponDefinition> extraWeapons = new();
    [SerializeField] private List<ModuleDefinition> extraModules = new();

    private readonly List<RoundReward> currentRewards = new();
    private readonly List<IRoundRewardSource> sources = new();
    private ReadOnlyCollection<RoundReward> readOnlyRewards;
    private bool processing;
    private bool sourcesConfigured;
    public int WaveIndex { get; private set; } = -1;
    public bool HasPendingReward { get; private set; }
    public bool IsProcessing => processing;
    public IReadOnlyList<RoundReward> CurrentRewards => readOnlyRewards ??= currentRewards.AsReadOnly();
    public event Action OnStateChanged;
    public event Action<RoundReward> OnRewardClaimed;

    private Sprite gearSprite;

    private Sprite researchSprite;

    private Sprite repairSprite;

    private void Awake()
    {
        gearSprite = Resources.Load<Sprite>("HUD/hud_Gear");
        researchSprite = Resources.Load<Sprite>("HUD/hud_researchBlueprint");
        repairSprite = Resources.Load<Sprite>("HUD/hud_RepairWrench");
    }

    public void RegisterSource(IRoundRewardSource source)
    {
        if (source != null && !sources.Contains(source)) sources.Add(source);
    }

    public bool PrepareWave(int waveIndex)
    {
        if (processing || HasPendingReward || waveIndex <= WaveIndex) return false;
        ConfigureSources();
        var pools = new List<(float weight, List<RoundReward> rewards)>();
        foreach (var source in sources)
        {
            if (source.Weight <= 0) continue;

            var candidates = new List<RoundReward>();

            foreach (var reward in source.Generate(waveIndex))
                if (reward != null && !string.IsNullOrEmpty(reward.Identity)) candidates.Add(reward);

            if (candidates.Count > 0) pools.Add((source.Weight, candidates));
        }
        var generated = new List<RoundReward>();
        while (generated.Count < 3 && pools.Count > 0)
        {
            float total = 0;
            foreach (var pool in pools) total += pool.weight;
            float roll = UnityEngine.Random.value * total;
            int selectedPool = pools.Count - 1;
            for (int i = 0; i < pools.Count; i++)
            {
                roll -= pools[i].weight;
                if (roll <= 0) { selectedPool = i; break; }
            }
            var choices = pools[selectedPool].rewards;
            var chosen = choices[UnityEngine.Random.Range(0, choices.Count)];
            generated.Add(chosen);
            for (int i = pools.Count - 1; i >= 0; i--)
            {
                pools[i].rewards.RemoveAll(x => x.Identity == chosen.Identity);
                if (pools[i].rewards.Count == 0) pools.RemoveAt(i);
            }
        }
        // If the catalog and coin range allow fewer than three unique outcomes, repeat only coins.
        while (generated.Count < 3) generated.Add(CreateCoinReward(UnityEngine.Random.Range(MinCoins, MaxCoins + 1)));
        WaveIndex = waveIndex;
        currentRewards.Clear();
        currentRewards.AddRange(generated);
        OnStateChanged?.Invoke();
        return true;
    }

    public bool CompleteWave(int waveIndex)
    {
        if (processing || HasPendingReward || waveIndex != WaveIndex || currentRewards.Count != 3) return false;
        HasPendingReward = true;
        OnStateChanged?.Invoke();
        return true;
    }

    public bool SelectReward(string id)
    {
        if (processing || !HasPendingReward) return false;
        var selected = currentRewards.Find(x => x.Id == id);
        if (selected == null) return false;
        processing = true;
        try
        {
            if (!selected.TryApply()) return false;
            HasPendingReward = false;
            currentRewards.Clear();
        }
        finally
        {
            processing = false;
            if (HasPendingReward) OnStateChanged?.Invoke();
        }
        OnRewardClaimed?.Invoke(selected);
        OnStateChanged?.Invoke();
        return true;
    }

    private int MinCoins => Mathf.Clamp(minimumCoins, 1, int.MaxValue - 1);
    private int MaxCoins => Mathf.Clamp(maximumCoins, MinCoins, int.MaxValue - 1);

    private void ConfigureSources()
    {
        if (sourcesConfigured) return;
        if (research == null) research = FindAnyObjectByType<ResearchUnlockManager>(FindObjectsInactive.Include);
        RegisterSource(new GeneratedRewardSource(GenerateCoins));
        RegisterSource(new GeneratedRewardSource(GenerateWeapons));
        RegisterSource(new GeneratedRewardSource(GenerateModules));
        RegisterSource(new GeneratedRewardSource(GenerateResearch));
        RegisterSource(new GeneratedRewardSource(GenerateRepair));
        sourcesConfigured = true;
    }

    private IEnumerable<RoundReward> GenerateCoins(int _)
    {
        var used = new HashSet<int>();
        int count = (int)Math.Min(3L, (long)MaxCoins - MinCoins + 1);
        for (int i = 0; i < count; i++)
        {
            int amount = UnityEngine.Random.Range(MinCoins, MaxCoins + 1);
            while (!used.Add(amount)) amount = amount == MaxCoins ? MinCoins : amount + 1;
            yield return CreateCoinReward(amount);
        }
    }

    private RoundReward CreateCoinReward(int amount) => new RoundReward("coins:" + amount, RoundRewardType.Coins,
        $"{amount:N0} GEARS", "Additional gears.", gearSprite, "SUPPLYS",
        $"+{amount:N0}", $"You will receive {amount:N0} gears.", "+",
        () => { if (PlayerEconomy.Instance == null) return false; PlayerEconomy.Instance.Add(amount); return true; });

    private IEnumerable<RoundReward> GenerateWeapons(int _)
    {
        var definitions = new HashSet<HandWeaponDefinition>(extraWeapons);
        var tree = WeaponTechTreeManager.Instance != null ? WeaponTechTreeManager.Instance.Definition : null;
        if (tree != null)
            foreach (var item in tree.Items) if (item != null) definitions.Add(item.Weapon);
        foreach (var weapon in definitions)
        {
            if (weapon == null || weapon.prefab == null) continue;
            yield return new RoundReward("weapon:" + weapon.GetEntityId(), RoundRewardType.Weapon,
                weapon.HoldableName, "Receive this weapon for free. No unlock required to use.",
                weapon.HoldableSprite, "FPS Weapon", weapon.HoldableName,
                $"{weapon.fireMode}  /  Magazine: {weapon.magazineSize}\nDamage: {weapon.fireStats.directDamage:N0}  /  Range: {weapon.fireStats.range:N0}\nNo inventory slots free: receive it close to you.", "W",
                () => weapon != null && PlayerInventory.Instance != null && PlayerInventory.Instance.TryGrantItem(weapon.prefab));
        }
    }

    private IEnumerable<RoundReward> GenerateModules(int _)
    {
        var definitions = new HashSet<ModuleDefinition>(extraModules);
        var tree = TechTreeManager.Instance != null ? TechTreeManager.Instance.Definition : null;
        if (tree != null)
            foreach (var item in tree.Items) if (item != null) definitions.Add(item.Module);
        foreach (var module in definitions)
        {
            if (module == null || module.ModulePrefab == null) continue;
            yield return new RoundReward("module:" + module.GetEntityId(), RoundRewardType.TurretModule,
                module.HoldableName, "Receive this turret module ready to install. No unlock required to use.",
                module.HoldableSprite, "TURRET MODULE", module.HoldableName,
                $"Slot: {module.ModuleType}\nAmount: 1\nNo inventory slots free: receive it close to you.", "M",
                () => module != null && PlayerInventory.Instance != null && PlayerInventory.Instance.TryGrantItem(module.ModulePrefab));
        }
    }

    private IEnumerable<RoundReward> GenerateResearch(int _)
    {
        if (research == null) yield break;
        yield return new RoundReward("research:1", RoundRewardType.Research, "RESEARCH BLUEPRINT",
            "One free blueprint to use in the lab console.", researchSprite, "RESEARCH", "+1 BLUEPRINT",
            "Remains available until used in the lab console.", "R",
            () => { if (research == null) return false; research.GrantFreeOpportunity(); return true; });
    }

    private IEnumerable<RoundReward> GenerateRepair(int _)
    {
        if (AttackableTargetManager.Instance == null) 
            yield break;
        yield return new RoundReward("repair:base", RoundRewardType.BaseRepair, "FULL BASE REPAIR",
            "Restore everything damaged or destroyed in the base", repairSprite, "MAINTENANCE", "REPAIR BASE",
            "Repair all structures in the base, destroyed included.", "+",
            () => { 
                if (AttackableTargetManager.Instance == null) 
                    return false; 
                AttackableTargetManager.Instance.RestoreBaseToFullHealth(); 
                return true; 
            });
    }
}

internal sealed class GeneratedRewardSource : IRoundRewardSource
{
    private readonly Func<int, IEnumerable<RoundReward>> generate;
    public float Weight { get; }
    public GeneratedRewardSource(Func<int, IEnumerable<RoundReward>> generate, float weight = 1)
    { this.generate = generate; Weight = weight; }
    public IEnumerable<RoundReward> Generate(int waveIndex) => generate(waveIndex);
}
