using System;
using UnityEngine;

public enum ResearchUnlockType { Weapon, TurretModule, Turret }

/// <summary>Immutable presentation snapshot. Identity is stable for the lifetime of the research manager.</summary>
public sealed class ResearchUnlockOption
{
    public string Id { get; }
    public ResearchUnlockType Type { get; }
    public string DisplayName { get; }
    public string Description { get; }
    public Sprite Icon { get; }
    public string Details { get; }

    internal Turret Turret { get; }
    private readonly Func<bool> tryUnlock;
    private readonly Func<bool> isAvailable;

    internal ResearchUnlockOption(string id, ResearchUnlockType type, string displayName,
        string description, Sprite icon, string details, Func<bool> isAvailable, Func<bool> tryUnlock,
        Turret turret = null)
    {
        Id = id;
        Type = type;
        DisplayName = displayName;
        Description = description;
        Icon = icon;
        Details = details;
        this.isAvailable = isAvailable;
        this.tryUnlock = tryUnlock;
        Turret = turret;
    }

    internal bool IsAvailable => isAvailable();
    internal bool TryUnlock() => IsAvailable && tryUnlock();
}
