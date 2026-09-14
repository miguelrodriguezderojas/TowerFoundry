using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Weapon Tech Tree/Definition")]
public class WeaponTechTreeDefinition : ScriptableObject
{
    [SerializeField] private List<WeaponTechTreeItemDefinition> items = new();

    public IReadOnlyList<WeaponTechTreeItemDefinition> Items =>
        items != null ? items : Array.Empty<WeaponTechTreeItemDefinition>();
}
