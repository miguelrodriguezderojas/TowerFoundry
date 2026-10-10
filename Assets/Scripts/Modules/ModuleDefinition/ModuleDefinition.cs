using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Modules/Module Definition")]
public class ModuleDefinition : HoldableDefinition
{
    public ModuleType ModuleType;

    public TurretModule ModulePrefab;

    public List<StatContribution> statsContributions;

    public int price;

    public float wearRepairCostPerUnit;

    public SoundDefinition assemblySfx;
}