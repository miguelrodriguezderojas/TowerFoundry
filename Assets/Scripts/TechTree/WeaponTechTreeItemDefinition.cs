using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The asset reference is the node's unique identity; unlock state lives in runtime progress.</summary>
[CreateAssetMenu(menuName = "Tower Foundry/Weapon Tech Tree/Item Definition")]
public class WeaponTechTreeItemDefinition : ScriptableObject
{
    [SerializeField] private HandWeaponDefinition weapon;
    [SerializeField] private List<WeaponTechTreeItemDefinition> requiredItems = new();

    public HandWeaponDefinition Weapon => weapon;
    public IReadOnlyList<WeaponTechTreeItemDefinition> RequiredItems => requiredItems != null ? requiredItems : Array.Empty<WeaponTechTreeItemDefinition>();

    public bool StartsUnlocked = false;
}
