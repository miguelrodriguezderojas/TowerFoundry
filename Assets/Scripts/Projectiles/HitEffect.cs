using UnityEngine;

public enum HitEffectType { DoT = 0, Slow = 1, Stun = 2 }

public abstract class HitEffect : ScriptableObject
{
    public abstract HitEffectType Type { get; }
    public abstract void Apply(Enemy enemy, Vector3 position, WeaponFireStats stats);
}
