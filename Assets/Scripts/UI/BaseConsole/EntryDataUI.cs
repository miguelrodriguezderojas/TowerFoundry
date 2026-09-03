using UnityEngine;

public class EntryDataUI : MonoBehaviour
{
    [SerializeField]
    private SpawnDirection direction;

    [SerializeField]
    private EnemyData enemyDataPrefab;

    [SerializeField]
    private Transform enemiesLayout;

    public void LoadEntryData(EntryData entryData)
    {
        ClearEnemyData();

        foreach(EnemyDefinition enemyDefinition in entryData.EnemiesDictionary.Keys)
        {
            int amount = 0;
            entryData.EnemiesDictionary.TryGetValue(enemyDefinition, out amount);

            InstantiateEnemyDataPrefab(enemyDefinition, amount);
        }
    }

    private void InstantiateEnemyDataPrefab(EnemyDefinition enemyDefinition, int amount)
    {
        EnemyData enemyData = Instantiate(enemyDataPrefab, enemiesLayout);
        enemyData.SetIcon(enemyDefinition.icon);
        enemyData.SetAmount(amount);
    }

    public SpawnDirection GetSpawnDirection()
    {
        return direction;
    }

    private void ClearEnemyData()
    {
        int childCount = enemiesLayout.childCount;

        for (int i = 0; i < childCount; i++)
        {
            Destroy(enemiesLayout.transform.GetChild(i).gameObject);
        }
    }
}
