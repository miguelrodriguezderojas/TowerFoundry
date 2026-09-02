using UnityEngine;

public class EntryData : MonoBehaviour
{
    [SerializeField]
    private SpawnDirection direction;

    [SerializeField]
    private EnemyData enemyDataPrefab;

    [SerializeField]
    private Transform enemiesLayout;

    public void LoadHordeData(HordeDefinition hordeDefinition)
    {

    }
}
