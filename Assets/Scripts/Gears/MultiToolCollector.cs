using System;
using UnityEngine;

public class MultiToolCollector : MonoBehaviour
{
    public event Action<Gear> OnScrewCollected;

    private void OnTriggerEnter(Collider other)
    {
        Gear screw = other.GetComponentInParent<Gear>();

        if (screw == null)
            return;

        OnScrewCollected?.Invoke(screw);
    }
}
