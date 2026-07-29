using UnityEngine;

public class ScrewCrusher : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Screw screw = other.GetComponentInParent<Screw>();

        if (screw == null)
            return;

        EconomyManager.Instance.AddScrews(1);

        Destroy(screw.gameObject);
    }
}
