using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Waves/Wave Definition")]
public class WaveDefinition : ScriptableObject
{
    public List<WaveAction> actions = new();
}
