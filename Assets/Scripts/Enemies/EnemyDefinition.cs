using UnityEngine;

[System.Serializable]
public class EnemyAttackStats
{
    public float attackDamage = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
}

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

    [Header("Attack")]
    public EnemyAttackType attackType;
    public EnemyAttackStats attackStats = new();

    [Header("Rewards")]
    public int gearsReward = 10;
}
