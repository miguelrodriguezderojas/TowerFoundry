using System.Collections.Generic;
using UnityEngine;

public class PoolingManager : MonoBehaviour
{
    public static PoolingManager Instance;

    [SerializeField]
    private List<PoolCatalogEntry> catalog;

    Dictionary<IPoolablePrefab, PrefabPool> pools = new Dictionary<IPoolablePrefab, PrefabPool>();

    private void Awake()
    {
        Instance = this;

        InitializePools();
    }

    private void InitializePools()
    {
        foreach (PoolCatalogEntry catalogEntry in catalog)
        {
            GameObject root = CreatePoolParent(catalogEntry.prefab.name);

            PrefabPool pool = new PrefabPool(catalogEntry.prefab, root.transform);

            IPoolablePrefab poolablePrefab = catalogEntry.prefab.GetComponent<IPoolablePrefab>();

            pools.Add(poolablePrefab, pool);

            pool.Prewarm(catalogEntry.initialCount);
        }
    }

    private GameObject CreatePoolParent(string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);

        return go;
    }

    public PrefabPool GetPrefabPool(IPoolablePrefab poolablePrefab)
    {
        pools.TryGetValue(poolablePrefab, out PrefabPool prefabPool);

        return prefabPool;
    }
}
