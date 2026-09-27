using System;
using System.Collections.Generic;
using UnityEngine;

public enum RoundRewardType { Coins, Weapon, TurretModule, Research, BaseRepair }

/// <summary>A generated result, including its fixed amount/item and presentation. Never rerolled by UI.</summary>
public sealed class RoundReward
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
    public string Identity { get; }
    public RoundRewardType Type { get; }
    public string Name { get; }
    public string Description { get; }
    public Sprite Icon { get; }
    public string Category { get; }
    public string Preview { get; }
    public string Details { get; }
    public string IconFallback { get; }
    private readonly Func<bool> apply;
    private bool claimed;

    public RoundReward(string identity, RoundRewardType type, string name, string description,
        Sprite icon, string category, string preview, string details, string iconFallback, Func<bool> apply)
    {
        Identity = identity; 
        Type = type; 
        Name = name; 
        Description = description; 
        Icon = icon;
        Category = category; 
        Preview = preview; 
        Details = details; 
        IconFallback = iconFallback;
        this.apply = apply ?? throw new ArgumentNullException(nameof(apply));
    }

    internal bool TryApply()
    {
        if (claimed) return false;
        claimed = true;
        if (apply()) return true;
        claimed = false;
        return false;
    }
}

/// <summary>Sources own availability and generation; future rarity/round rules belong here.</summary>
public interface IRoundRewardSource
{
    float Weight { get; }
    IEnumerable<RoundReward> Generate(int waveIndex);
}
