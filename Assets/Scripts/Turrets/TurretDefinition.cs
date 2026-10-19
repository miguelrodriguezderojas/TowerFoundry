using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Turret/Definition", fileName = "TurretDefinition")]
public class TurretDefinition : ScriptableObject
{
    public string turretName;

    public List<ModuleType> requiredSlots;

    public TurretFloor turretFloor;

    public List<StatContribution> defaultStats;
}

public enum TurretFloor
{
    Floor1 = 1,
    Floor2 = 2,
    Floor3 = 3
}
