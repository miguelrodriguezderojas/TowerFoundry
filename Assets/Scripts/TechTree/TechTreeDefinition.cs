using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Tech Tree/Definition")]
public class TechTreeDefinition : ScriptableObject
{
    [SerializeField]
    private List<TechTreeItemDefinition> items;

    public IReadOnlyList<TechTreeItemDefinition> Items => items;
}