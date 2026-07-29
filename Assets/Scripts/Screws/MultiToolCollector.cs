using System;
using UnityEngine;

public class MultiToolCollector : MonoBehaviour
{
    public event Action<Screw> OnScrewCollected;

    private void OnTriggerEnter(Collider other)
    {
        Screw screw = other.GetComponentInParent<Screw>();

        if (screw == null)
            return;

        OnScrewCollected?.Invoke(screw);
    }
}
