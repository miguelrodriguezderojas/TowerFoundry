using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Turret/Definition", fileName = "TurretDefinition")]
public class TurretDefinition : ScriptableObject
{
    public List<ModuleSlot> requiredSlots;
}
