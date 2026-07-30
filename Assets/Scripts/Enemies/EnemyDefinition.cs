using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Enemies/Enemy Definition")]
public class EnemyDefinition : ScriptableObject
{
    [Header("General")]
    public string enemyName;
    public Sprite icon;

    [Header("Prefab")]
    public Enemy prefab;

    [Header("Stats")]
    public float maxHealth = 100;
    public float moveSpeed = 3;

    [Header("Rewards")]
    public int screwsReward = 10;
}