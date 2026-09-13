using System;
using UnityEngine;

public class StorageFinder : MonoBehaviour
{
    public static StorageFinder Instance;

    [SerializeField]
    private LayerMask storageLayer;

    [SerializeField]
    private int detectionRange;

    private IScrewStorage currentStorage;

    public event Action<IScrewStorage> OnCurrentStoragerChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        TryFindStorage();
    }

    private void TryFindStorage()
    {
        Ray ray = new(Camera.main.transform.position, Camera.main.transform.forward);

        IScrewStorage storage = null;

        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, storageLayer))
        {
            foreach (MonoBehaviour component in hit.collider.GetComponentsInParent<MonoBehaviour>())
            {
                if (component is IScrewStorage screwStorage)
                {
                    storage = screwStorage;
                    break;
                }
            }
        }

        if (storage == currentStorage)
            return;

        currentStorage = storage;

        OnCurrentStoragerChanged?.Invoke(storage);
    }
}
