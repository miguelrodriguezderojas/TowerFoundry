using System.Collections.Generic;
using UnityEngine;

public class GearsPool : MonoBehaviour
{
    public static GearsPool instance;

    [SerializeField]
    private Gear gearPrefab;

    [SerializeField]
    private int poolSize = 500;

    // Tuercas disponibles para ser utilizadas.
    private Queue<Gear> availableGears = new();

    // Tuercas actualmente activas, ordenadas de más antigua a más nueva.
    private LinkedList<Gear> activeGears = new();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            Gear gear = Instantiate(gearPrefab, transform);

            gear.gameObject.SetActive(false);

            availableGears.Enqueue(gear);
        }
    }

    public Gear GetGear()
    {
        Gear gear;

        // Si quedan tuercas libres, utilizamos una de ellas.
        if (availableGears.Count > 0)
        {
            gear = availableGears.Dequeue();
        }
        else
        {
            // No quedan tuercas libres.
            // Reutilizamos la más antigua.
            gear = activeGears.First.Value;

            RemoveActiveGear(gear);
        }

        // Activamos la tuerca.
        gear.gameObject.SetActive(true);
        gear.StopAttraction();
        gear.ResetRigidbody();

        // La añadimos al final de las tuercas activas.
        gear.activeNode = activeGears.AddLast(gear);

        return gear;
    }

    public void ReturnGear(Gear gear)
    {
        // Si estaba activa, la eliminamos de activeGears.
        RemoveActiveGear(gear);

        gear.gameObject.SetActive(false);
        gear.StopAttraction();

        // Vuelve a estar disponible para reutilizarse.
        availableGears.Enqueue(gear);
    }

    private void RemoveActiveGear(Gear gear)
    {
        if (gear.activeNode == null)
            return;

        activeGears.Remove(gear.activeNode);
        gear.activeNode = null;
    }
}