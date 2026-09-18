using System.Collections.Generic;

public enum WeaponTechTreeItemState
{
    Locked,
    Available,
    Unlocked
}

/// <summary>Runtime snapshot of a configured tree, including its default unlocks.</summary>
public sealed class WeaponTechTreeProgress
{
    private readonly List<WeaponTechTreeItemDefinition> items = new();
    private readonly Dictionary<WeaponTechTreeItemDefinition, HashSet<WeaponTechTreeItemDefinition>> requirements = new();
    private readonly HashSet<WeaponTechTreeItemDefinition> unlockedItems = new();
    private readonly Dictionary<HandWeaponDefinition, WeaponTechTreeItemDefinition> itemsByWeapon = new();

    public IReadOnlyList<WeaponTechTreeItemDefinition> Items => items.AsReadOnly();

    /// <summary>Builds a valid tree without modifying definitions or existing progress.</summary>
    public static bool TryCreate(IReadOnlyList<WeaponTechTreeItemDefinition> definitions,
        out WeaponTechTreeProgress progress, out string error)
    {
        progress = null;
        error = null;
        if (definitions == null)
        {
            error = "No WeaponTechTreeDefinition configured.";
            return false;
        }

        var candidate = new WeaponTechTreeProgress();
        var weapons = new HashSet<HandWeaponDefinition>();
        foreach (var item in definitions)
        {
            if (item == null) { error = "Missing node reference."; return false; }
            if (candidate.requirements.ContainsKey(item)) { error = "Duplicate node: " + item.name; return false; }
            if (item.Weapon == null) { error = "Missing weapon on node: " + item.name; return false; }
            if (!weapons.Add(item.Weapon)) { error = "Multiple nodes unlock the same weapon: " + item.Weapon.name; return false; }

            candidate.items.Add(item);
            candidate.itemsByWeapon.Add(item.Weapon, item);
            candidate.requirements.Add(item, new HashSet<WeaponTechTreeItemDefinition>(item.RequiredItems));
        }

        var remaining = new Dictionary<WeaponTechTreeItemDefinition, int>();
        var children = new Dictionary<WeaponTechTreeItemDefinition, List<WeaponTechTreeItemDefinition>>();
        foreach (var item in candidate.items)
            children.Add(item, new List<WeaponTechTreeItemDefinition>());

        var ready = new Queue<WeaponTechTreeItemDefinition>();
        foreach (var item in candidate.items)
        {
            foreach (var requiredItem in candidate.requirements[item])
            {
                if (requiredItem == null) { error = "Missing requirement on node: " + item.name; return false; }
                if (requiredItem == item) { error = "Self dependency on node: " + item.name; return false; }
                if (!children.ContainsKey(requiredItem))
                {
                    error = "Node '" + item.name + "' requires an unregistered node: " + requiredItem.name;
                    return false;
                }
                children[requiredItem].Add(item);
            }

            remaining.Add(item, candidate.requirements[item].Count);
            if (remaining[item] == 0)
                ready.Enqueue(item);
        }

        // Process dependencies iteratively so malformed cycles cannot recurse indefinitely.
        int visited = 0;
        while (ready.Count > 0)
        {
            var item = ready.Dequeue();
            visited++;
            if (item.StartsUnlocked) candidate.Unlock(item);
            foreach (var child in children[item])
                if (--remaining[child] == 0)
                    ready.Enqueue(child);
        }
        if (visited != candidate.items.Count)
        {
            error = "Weapon tech tree contains a dependency cycle.";
            return false;
        }

        progress = candidate;
        return true;
    }

    public bool TryGetItem(HandWeaponDefinition weapon, out WeaponTechTreeItemDefinition item)
    {
        item = null;
        return weapon != null && itemsByWeapon.TryGetValue(weapon, out item);
    }

    public bool IsUnlocked(WeaponTechTreeItemDefinition item)
    {
        return item != null && unlockedItems.Contains(item);
    }

    public bool MeetsRequirements(WeaponTechTreeItemDefinition item)
    {
        if (item == null || item.Weapon == null || !requirements.TryGetValue(item, out var requiredItems))
            return false;

        foreach (var requiredItem in requiredItems)
            if (!IsUnlocked(requiredItem))
                return false;

        return true;
    }

    /// <summary>Missing direct dependencies from the configured snapshot, in tree order.</summary>
    public List<WeaponTechTreeItemDefinition> GetMissingPrerequisites(WeaponTechTreeItemDefinition item)
    {
        var missing = new List<WeaponTechTreeItemDefinition>();
        if (item == null || !requirements.TryGetValue(item, out var requiredItems)) return missing;
        foreach (var candidate in items)
            if (requiredItems.Contains(candidate) && !IsUnlocked(candidate)) missing.Add(candidate);
        return missing;
    }

    /// <summary>Null or unregistered nodes are treated as locked and cannot be unlocked.</summary>
    public WeaponTechTreeItemState GetState(WeaponTechTreeItemDefinition item)
    {
        if (IsUnlocked(item))
            return WeaponTechTreeItemState.Unlocked;

        return MeetsRequirements(item) ? WeaponTechTreeItemState.Available : WeaponTechTreeItemState.Locked;
    }

    public bool Unlock(WeaponTechTreeItemDefinition item)
    {
        return MeetsRequirements(item) && unlockedItems.Add(item);
    }

    /// <summary>Returns a fresh candidate list that callers may filter or shuffle.</summary>
    public List<WeaponTechTreeItemDefinition> GetAvailableLockedWeapons()
    {
        var available = new List<WeaponTechTreeItemDefinition>();
        foreach (var item in items)
            if (GetState(item) == WeaponTechTreeItemState.Available)
                available.Add(item);

        return available;
    }
}
