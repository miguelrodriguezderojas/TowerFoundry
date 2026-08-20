using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/ProjectileDefinition")]
public class ProjectileDefinition : ScriptableObject
{
    public string projectileName;

    public List<HitEffect> effects;

    public Projectile projectilePrefab;

    public float speed;

    public float lifetime;

    public int piercings;

    public GameObject impactPrefab;
}
