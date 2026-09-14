using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Turret/Definition", fileName = "TurretDefinition")]
public class TurretDefinition : ScriptableObject
{
    public string turretName;

    public List<ModuleSlot> requiredSlots;

    public TurretFloor turretFloor;
}

public enum TurretFloor
{
    Floor1 = 1,
    Floor2 = 2,
    Floor3 = 3
}
