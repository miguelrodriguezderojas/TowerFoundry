using System;
using UnityEngine;

public class StorageFinder : MonoBehaviour
{
    public static StorageFinder Instance;

    [SerializeField]
    private LayerMask storageLayer;

    [SerializeField]
    private int detectionRange;

    private ScrewStorage currentStorage;

    public event Action<ScrewStorage> OnCurrentStoragerChanged;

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

        ScrewStorage storage = null;

        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, storageLayer))
        {
            storage = hit.collider.GetComponentInParent<ScrewStorage>();
        }

        if (storage == currentStorage)
            return;

        currentStorage = storage;

        OnCurrentStoragerChanged?.Invoke(storage);
    }
}
