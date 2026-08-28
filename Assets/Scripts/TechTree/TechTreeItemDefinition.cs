using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Tech Tree/Item Definition")]
public class TechTreeItemDefinition : ScriptableObject
{
    [SerializeField] private ModuleDefinition module;
    [SerializeField] private int unlockCost;

    [SerializeField] private List<TechTreeItemDefinition> prerequisites;

    [SerializeField] private bool defaultUnlocked = false;

    public ModuleDefinition Module => module;
    public int UnlockCost => unlockCost;
    public IReadOnlyList<TechTreeItemDefinition> Prerequisites => prerequisites;
    public bool DefaultUnlocked => defaultUnlocked;
}