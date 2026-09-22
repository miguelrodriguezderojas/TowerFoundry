using UnityEngine;

[RequireComponent (typeof(Collider))]
public class HordeSpawn : MonoBehaviour
{
    public SpawnDirection direction;

    private BoxCollider spawnCollider;

    private void Start()
    {
        spawnCollider = GetComponent<BoxCollider>();
    }

    public Vector3 GetSpawnPoint()
    {
        Bounds bounds = spawnCollider.bounds;

        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            bounds.center.y,
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
}

public enum SpawnDirection
{
    North = 0,
    West = 3,
    East = 2,
    South = 1,
    Everything = 4
}