using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/ModuleDefinition")]
public class ModuleDefinition : ScriptableObject
{
    public string moduleName;

    public Sprite moduleIcon;

    public ModuleSlot slot;

    public WorldModule modulePrefab;

    public List<StatContribution> statsContributions;

    public List<HitType> hitTypes = new();

    public List<HitEffect> hitEffects = new();

    public List<ModuleSlot> requiredModules;

    public List<ModuleSlot> parentModule;

    public int price;

    public float wearRepairCostPerUnit;

    public SoundDefinition shotSfx;

    public SoundDefinition assemblySfx;
}