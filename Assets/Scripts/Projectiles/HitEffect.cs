using UnityEngine;

public abstract class HitEffect : ScriptableObject
{
    public abstract void Apply(Enemy enemy, Vector3 position);
}