using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileBalanceConfig", menuName = "Tower Foundry/Balance/Projectile Balance")]
public class ProjectileBalanceConfig : ScriptableObject
{
    [Header("Explosion")]
    public PowerScaling explosionDamage;
    public SizeScaling explosionRadius;

    [Header("DoT")]
    public PowerScaling dotDamage;
    public float dotDuration = 5f;

    [Header("Slow")]
    public PowerScaling slow;
    public float slowDuration = 5f;

    [Header("AoE")]
    public SizeScaling aoeRadius;
    public float aoeDuration = 5f;

    [Header("Seeking")]
    public PowerScaling seekings;
    public SizeScaling seekingRadius;
}