using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField]
    private Transform spawnPoint;

    [SerializeField]
    private PathDefinition path;

    public void SpawnEnemy(EnemyDefinition enemyDefinition)
    {
        Enemy enemy = Instantiate(enemyDefinition.prefab, spawnPoint.position, spawnPoint.rotation);
        enemy.Initialize(enemyDefinition, path);
    }
}