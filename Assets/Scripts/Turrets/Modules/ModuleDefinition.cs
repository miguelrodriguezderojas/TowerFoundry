using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/ModuleDefinition")]
public class ModuleDefinition : ScriptableObject
{
    public string moduleName;

    public ModuleType type;

    public WorldModule worldPrefab;

    public BuiltModule builtPrefab;

    public ModuleEffect[] effects;

    public List<ModuleType> requiredModules;

    public List<ModuleType> parentModule;
}