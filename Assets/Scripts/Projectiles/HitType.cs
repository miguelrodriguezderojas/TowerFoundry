using UnityEngine;

public enum HitTypeType { None = 0, Direct = 1, Explosive = 2 }

public abstract class HitType : ScriptableObject
{
    public abstract HitTypeType Type { get; }
    public abstract void Apply(Enemy target, Vector3 position, ProjectileRuntimeData data);
}
