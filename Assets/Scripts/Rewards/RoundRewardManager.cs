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

    private void Awake()
    {
        gearSprite = Resources.Load<Sprite>("HUD/hud_Gear");
        researchSprite = Resources.Load<Sprite>("HUD/hud_researchBlueprint");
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
        $"{amount:N0} TUERCAS", "Se añaden directamente a tu saldo global.", gearSprite, "SUMINISTROS",
        $"+{amount:N0}", $"Recibirás exactamente {amount:N0} tuercas.", "+",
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
                weapon.weaponName, "Recibe esta arma con su munición inicial. No requiere desbloqueo.",
                weapon.icon, "ARMA FPS", weapon.weaponName,
                $"{weapon.fireMode}  /  Cargador: {weapon.magazineSize}\nDaño: {weapon.fireStats.directDamage:N0}  /  Alcance: {weapon.fireStats.range:N0}\nInventario lleno: se entrega junto a ti.", "W",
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
            if (module == null || module.modulePrefab == null) continue;
            yield return new RoundReward("module:" + module.GetEntityId(), RoundRewardType.TurretModule,
                module.moduleName, "Recibe una unidad de este módulo, lista para instalar. No requiere desbloqueo.",
                module.moduleIcon, "MÓDULO DE TORRETA", module.moduleName,
                $"Slot: {module.slot}\nCantidad: 1\nInventario lleno: se entrega junto a ti.", "M",
                () => module != null && PlayerInventory.Instance != null && PlayerInventory.Instance.TryGrantItem(module.modulePrefab));
        }
    }

    private IEnumerable<RoundReward> GenerateResearch(int _)
    {
        if (research == null) yield break;
        yield return new RoundReward("research:1", RoundRewardType.Research, "PLANO TECNOLÓGICO",
            "Una oportunidad gratuita en la consola de investigación.", researchSprite, "INVESTIGACIÓN", "+1 PLANO",
            "Se conserva hasta usarlo en Research. Allí elegirás entre las tecnologías disponibles.", "R",
            () => { if (research == null) return false; research.GrantFreeOpportunity(); return true; });
    }

    private IEnumerable<RoundReward> GenerateRepair(int _)
    {
        if (AttackableTargetManager.Instance == null) 
            yield break;
        yield return new RoundReward("repair:base", RoundRewardType.BaseRepair, "REPARACIÓN COMPLETA",
            "Restaura toda la vida de las estructuras reparables de la base.", null, "MANTENIMIENTO", "REPARAR BASE",
            "Repara todas las estructuras de la base, incluidas las destruidas, y restaura sus elementos asociados.", "+",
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
