using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

/// <summary>Owns paid/free research independently of console visibility. No disk/save-game persistence.</summary>
public sealed class ResearchUnlockManager : MonoBehaviour
{
    [SerializeField, Min(0)] private int researchPrice = 250;
    [SerializeField] private PlayerEconomy economy;
    [SerializeField] private WeaponTechTreeManager weaponTechTree;
    [SerializeField] private TechTreeManager moduleTechTree;
    [SerializeField] private TurretManager turretManager;

    private readonly List<ResearchUnlockOption> currentOptions = new();
    private readonly Dictionary<UnityEngine.Object, string> identities = new();
    private ReadOnlyCollection<ResearchUnlockOption> readOnlyOptions;
    private bool processing;
    private bool subscribed;
    private int freeOpportunities;

    public int ResearchPrice => Mathf.Max(0, researchPrice);
    public int AvailableBalance => economy != null ? economy.AvailableBalance : 0;
    public bool HasPendingOpportunity => currentOptions.Count > 0;
    public IReadOnlyList<ResearchUnlockOption> CurrentOptions => readOnlyOptions ??= currentOptions.AsReadOnly();
    public bool HasAvailableUnlocks => BuildPool().Count > 0;
    public int FreeOpportunities => freeOpportunities;
    public bool CanPurchase => !processing && !HasPendingOpportunity &&
        (freeOpportunities > 0 || economy != null && economy.CanAfford(ResearchPrice)) && HasAvailableUnlocks;

    public void GrantFreeOpportunity()
    {

        freeOpportunities++;

        NotificationManager.Instance.Show(GetFreeResearchAddedNotification());

        NotifyStateChanged();
    }

    private NotificationData GetFreeResearchAddedNotification()
    {
        NotificationData notification = new NotificationData()
        {
            NotificationId = "free_research",
            Type = NotificationType.Stay,
            Header = "RESEARCH BLUEPRINTS",
            Content = "Free to claim at the lab console",
            Counter = freeOpportunities.ToString()
        };

        return notification;
    }

    public event Action OnStateChanged;
    public event Action<IReadOnlyList<ResearchUnlockOption>> OnOpportunityGenerated;
    public event Action<ResearchUnlockOption> OnUnlockSelected;
    public event Action OnOpportunityCompleted;

    private void OnEnable() => ConnectSources();
    private void Start() => RefreshAvailability();
    private void OnDisable() => DisconnectSources();

    // Called on opening the console as well as at startup; it never changes a pending offer.
    public void RefreshAvailability()
    {
        DisconnectSources();
        ConnectSources();
        NotifyStateChanged();
    }

    private void ConnectSources()
    {
        if (subscribed) return;
        if (economy == null) economy = PlayerEconomy.Instance;
        if (weaponTechTree == null) weaponTechTree = WeaponTechTreeManager.Instance;
        if (moduleTechTree == null) moduleTechTree = TechTreeManager.Instance;
        if (turretManager == null) turretManager = TurretManager.Instance;
        if (economy != null) economy.OnAvailableBalanceChanged += HandleBalance;
        if (weaponTechTree != null)
        {
            weaponTechTree.OnWeaponUnlocked += HandleWeapon;
            weaponTechTree.OnTreeConfigured += NotifyStateChanged;
        }
        if (moduleTechTree != null)
        {
            moduleTechTree.OnItemStateChanged += HandleModule;
            moduleTechTree.OnTreeConfigured += NotifyStateChanged;
        }
        if (turretManager != null) turretManager.OnUnlockAvailabilityChanged += NotifyStateChanged;
        subscribed = true;
    }

    private void DisconnectSources()
    {
        if (!subscribed) return;
        if (economy != null) economy.OnAvailableBalanceChanged -= HandleBalance;
        if (weaponTechTree != null)
        {
            weaponTechTree.OnWeaponUnlocked -= HandleWeapon;
            weaponTechTree.OnTreeConfigured -= NotifyStateChanged;
        }
        if (moduleTechTree != null)
        {
            moduleTechTree.OnItemStateChanged -= HandleModule;
            moduleTechTree.OnTreeConfigured -= NotifyStateChanged;
        }
        if (turretManager != null) turretManager.OnUnlockAvailabilityChanged -= NotifyStateChanged;
        subscribed = false;
    }

    private void HandleBalance(int _) => NotifyStateChanged();
    private void HandleWeapon(WeaponTechTreeItemDefinition _) => NotifyStateChanged();
    private void HandleModule(TechTreeItemDefinition _) => NotifyStateChanged();
    private void NotifyStateChanged()
    {
        if (!processing) OnStateChanged?.Invoke();
    }

    public bool GenerateOpportunity()
    {
        if (processing || HasPendingOpportunity) return false;
        bool useFree = freeOpportunities > 0;
        if (!useFree && (economy == null || !economy.CanAfford(ResearchPrice))) return false;
        var pool = BuildPool();
        if (pool.Count == 0) return false;

        // Reserve candidates before spending: synchronous economy callbacks cannot reroll or buy twice.
        var selected = new List<ResearchUnlockOption>();
        while (pool.Count > 0 && selected.Count < 3)
        {
            int index = UnityEngine.Random.Range(0, pool.Count);
            if (pool[index].Type == ResearchUnlockType.Turret)
            {
                var slots = new List<Turret>();
                foreach (var option in pool)
                    if (option.Type == ResearchUnlockType.Turret) slots.Add(option.Turret);
                var turret = turretManager.SelectBlockedTurret(slots);
                index = pool.FindIndex(option => option.Turret == turret && option.Type == ResearchUnlockType.Turret);
                if (index < 0) return false;
            }
            selected.Add(pool[index]);
            pool.RemoveAt(index);
        }

        processing = true;
        try
        {
            if (useFree)
            {
                freeOpportunities--;
                if(freeOpportunities <= 0)
                {
                    NotificationManager.Instance.Hide("free_research");
                }
                else
                {
                    NotificationManager.Instance.Show(GetFreeResearchAddedNotification());
                }
            }
            else if (!economy.TrySpend(ResearchPrice))
            {
                return false;
            }

            currentOptions.AddRange(selected);
            OnOpportunityGenerated?.Invoke(CurrentOptions);
        }
        finally
        {
            processing = false;
            NotifyStateChanged();
        }
        return true;
    }

    public bool SelectUnlock(string optionId)
    {
        if (processing || !HasPendingOpportunity || string.IsNullOrEmpty(optionId)) return false;
        var selected = currentOptions.Find(option => option.Id == optionId);
        if (selected == null) return false;
        processing = true;
        try
        {
            // A stale selection preserves the paid offer; it never consumes or replaces the other choices.
            if (!selected.TryUnlock()) return false;
            currentOptions.Clear();
            OnUnlockSelected?.Invoke(selected);
            OnOpportunityCompleted?.Invoke();
            return true;
        }
        finally
        {
            processing = false;
            NotifyStateChanged();
        }
    }

    private string Identity(UnityEngine.Object target, ResearchUnlockType type)
    {
        if (!identities.TryGetValue(target, out string id))
        {
            id = type + ":" + Guid.NewGuid().ToString("N");
            identities.Add(target, id);
        }
        return id;
    }

    private List<ResearchUnlockOption> BuildPool()
    {
        var pool = new List<ResearchUnlockOption>();
        var seen = new HashSet<string>();
        void Add(ResearchUnlockOption option)
        {
            if (option.IsAvailable && seen.Add(option.Id)) pool.Add(option);
        }
        if (weaponTechTree != null)
            foreach (var item in weaponTechTree.GetAvailableLockedWeapons())
            {
                var weapon = item.Weapon;
                Add(new ResearchUnlockOption(Identity(weapon, ResearchUnlockType.Weapon), ResearchUnlockType.Weapon,
                    weapon.HoldableName, "Unlock this weapon for purchase at the armory.", weapon.HoldableSprite,
                    $"{weapon.fireMode} / Magazine: {weapon.magazineSize}",
                    () => weaponTechTree != null && item != null && weaponTechTree.GetItemState(item) == WeaponTechTreeItemState.Available,
                    () => weaponTechTree.Unlock(item)));
            }
        if (moduleTechTree != null)
            foreach (var item in moduleTechTree.GetAvailableUnlocks())
            {
                var module = item.Module;
                Add(new ResearchUnlockOption(Identity(module, ResearchUnlockType.TurretModule), ResearchUnlockType.TurretModule,
                    module.HoldableName, "Unlock this module for purchase at the workbench.", module.HoldableSprite,
                    $"Module slot: {module.ModuleType}",
                    () => moduleTechTree != null && item != null && moduleTechTree.GetAvailableUnlocks().Contains(item),
                    () => moduleTechTree.TryUnlockAvailableItem(item)));
            }
        if (turretManager != null)
            foreach (var turret in turretManager.GetAvailableBlockedTurrets())
            {
                var position = turret.transform.position;
                Add(new ResearchUnlockOption(Identity(turret, ResearchUnlockType.Turret), ResearchUnlockType.Turret,
                    $"Turret slot / Floor {turret.Floor}", "Activate this turret slot to start installing modules.", null,
                    $"Directions: {FormatDirections(turret.GetSpawnDirections())}.",
                    () => turretManager != null && turret != null && turretManager.GetAvailableBlockedTurrets().Contains(turret),
                    () => turretManager.TryUnlockTurret(turret), turret));
            }
        return pool;
    }

    private static string FormatDirections(IReadOnlyList<SpawnDirection> directions)
    {
        var labels = new List<string>();
        var seen = new HashSet<SpawnDirection>();
        if (directions != null)
            foreach (var direction in directions)
            {
                if (direction == SpawnDirection.Everything) return "All directions";
                if (!seen.Add(direction)) continue;
                switch (direction)
                {
                    case SpawnDirection.North: labels.Add("North"); break;
                    case SpawnDirection.East: labels.Add("East"); break;
                    case SpawnDirection.South: labels.Add("South"); break;
                    case SpawnDirection.West: labels.Add("West"); break;
                }
            }
        return labels.Count > 0 ? string.Join(" / ", labels) : "Not specified";
    }
}
