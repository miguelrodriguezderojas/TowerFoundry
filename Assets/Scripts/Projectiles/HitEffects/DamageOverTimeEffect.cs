using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Damage Overt Time", fileName = "DoT")]
public class DamageOverTimeEffect : HitEffect
{
    public float TotalDamage;

    public float TotalTime;

    public override void Apply(Enemy enemy, Vector3 position)
    {
        if(enemy == null) 
            return;

        DamageOverTime dot = new DamageOverTime
        {
            DamagePerSecond = TotalDamage / TotalTime,
            RemainingTime = TotalTime
        };

        enemy.TakeDamageOverTime(dot);
    }
}

public struct DamageOverTime
{
    public float DamagePerSecond;

    public float RemainingTime;
}