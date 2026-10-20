using System.Collections.Generic;
using UnityEngine;

public class PrefabPool
{
    private GameObject prefab;

    public GameObject Prefab => prefab;

    private Transform root;

    private Queue<IPoolablePrefab> available = new Queue<IPoolablePrefab>();

    HashSet<IPoolablePrefab> rented = new HashSet<IPoolablePrefab>();

    public PrefabPool(GameObject prefab, Transform root)
    {
        this.prefab = prefab;
        this.root = root;
    }

    public void Prewarm(int count)
    {
        root.gameObject.SetActive(false);

        for (int i = 0; i < count; i++)
        {
            GameObject instance = GameObject.Instantiate(prefab);
            instance.SetActive(false);

            IPoolablePrefab poolable = instance.GetComponent<IPoolablePrefab>();

            if (poolable == null)
                return;

            poolable.InitializePool(this);

            available.Enqueue(poolable);

            instance.transform.SetParent(root.transform, false);
        }

        root.gameObject.SetActive(true);
    }

    public IPoolablePrefab Rent()
    {
        IPoolablePrefab rentPrefab = available.Dequeue();

        rented.Add(rentPrefab);

        rentPrefab.OnRent();

        return rentPrefab;
    }

    public void Return(IPoolablePrefab poolablePrefab)
    {
        if (rented.Contains(poolablePrefab))
        {
            rented.Remove(poolablePrefab);

            poolablePrefab.OnReturn();

            if (!available.Contains(poolablePrefab))
                available.Enqueue(poolablePrefab);  
        }
    }
}
