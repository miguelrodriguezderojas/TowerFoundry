using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/ProjectileDefinition")]
public class ProjectileDefinition : ScriptableObject
{
    public string projectileName;
    public Projectile projectilePrefab;
    public GameObject impactPrefab;
}
