using UnityEngine;

public class ScrewCollector : MonoBehaviour
{
    [SerializeField]
    private MultiTool multiTool;

    private void OnTriggerEnter(Collider other)
    {
        if (!multiTool.AcceptsScrews())
            return;

        Screw screw = other.GetComponentInParent<Screw>();

        if (screw == null)
            return;

        multiTool.AddScrew(screw);

        Destroy(screw.gameObject);
    }
}
