using System.Collections.Generic;
using UnityEngine;

public class PathDefinition : MonoBehaviour
{
    [SerializeField]
    private List<Transform> waypoints = new();

    public IReadOnlyList<Transform> Waypoints => waypoints;

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count == 0)
            return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null)
                continue;

            // Dibuja el punto
            Gizmos.DrawSphere(waypoints[i].position, 0.2f);

            // Dibuja la línea al siguiente
            if (i < waypoints.Count - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }
    }
}