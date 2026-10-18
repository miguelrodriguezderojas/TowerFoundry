using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Enemy Slow Visual Settings")]
public sealed class EnemySlowVisualSettings : ScriptableObject
{
    public Material frostMaterial;
    public Material particleMaterial;

    [Header("Transitions")]
    [Min(0.01f)] public float appearDuration = 0.15f;
    [Min(0.01f)] public float disappearDuration = 0.3f;
    [Range(0f, 1f)] public float frostOpacity = 0.8f;

    [Header("Ice fragments (per enemy)")]
    [Min(0f)] public float particlesPerSecond = 5f;
    [Min(0)] public int applicationBurst = 10;
    [Min(0)] public int thawBurst = 5;
    [Min(1)] public int maxParticles = 32;
    [Min(0.01f)] public float particleLifetime = 0.65f;
    [Min(0.001f)] public float particleSize = 0.045f;
    public Color particleColor = new Color(0.65f, 0.9f, 1f, 0.85f);
}
