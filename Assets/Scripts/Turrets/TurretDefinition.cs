using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Turret/Definition", fileName = "TurretDefinition")]
public class TurretDefinition : ScriptableObject
{
    public string turretName;

    public List<ModuleSlot> requiredSlots;

    public TurretTier turretTier;
}

public enum TurretTier
{
    Tier1 = 1,
    Tier2 = 2,
    Tier3 = 3
}
