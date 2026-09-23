using UnityEngine;

[RequireComponent (typeof(Collider))]
public class HordeSpawn : MonoBehaviour
{
    public SpawnDirection direction;

    [SerializeField]
    private LayerMask groundLayer;

    [SerializeField]
    private float raycastHeight = 100f;

    private BoxCollider spawnCollider;

    private void Start()
    {
        spawnCollider = GetComponent<BoxCollider>();
    }

    public Vector3 GetSpawnPoint()
    {
        Bounds bounds = spawnCollider.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);

        Vector3 rayOrigin = new Vector3(
            x,
            bounds.max.y + raycastHeight,
            z
        );

        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit hit,
            raycastHeight * 2f,
            groundLayer))
        {
            return hit.point;
        }

        Debug.LogWarning($"No se encontró suelo para el spawn {name}");

        return new Vector3(x, bounds.center.y, z);
    }
}

public enum SpawnDirection
{
    North = 0,
    South = 1,
    East = 2,
    West = 3,
    Everything = 4
}