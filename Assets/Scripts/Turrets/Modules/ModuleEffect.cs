using UnityEngine;

public abstract class ModuleEffect : ScriptableObject
{
    public abstract void Apply(Turret turret);
}