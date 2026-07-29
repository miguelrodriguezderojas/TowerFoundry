using System.Collections.Generic;
using UnityEngine;

public class MultiTool : Holdable, IInteractable
{
    public bool CanInteract => true;

    private bool absorbing = false;

    private bool ejecting = false;

    [SerializeField] private Transform attractionPoint;

    [SerializeField] private float attractionRadius = 5f;

    [SerializeField] private float attractionAngle = 35f;

    [SerializeField] private LayerMask screwLayer;

    [SerializeField] private float searchInterval = 0.1f;

    private float nextSearchTime;

    private float screwAmount = 0;

    private List<Screw> currentAttractedScrews = new List<Screw>();

    private void Update()
    {
        if (absorbing)
        {
            if (Time.time >= nextSearchTime)
            {
                SearchScrews();

                nextSearchTime = Time.time + searchInterval;
            }
        }

        if (ejecting)
        {
            // Expulsar tornillos
        }
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
    }

    public override void UseItem(Player player)
    {
        if (ejecting)
            return;
        absorbing = true;
    }

    public override void CancelUseItem(Player player)
    {
        if(absorbing)
        {
            TryStopAttractingScrews();
        }

        absorbing = false;
    }

    public override void AlternativeUseItem(Player player)
    {
        if (absorbing)
            return;
        ejecting = true;
    }

    public override void CancelAlternativeUseItem(Player player)
    {
        ejecting = false;
    }

    private void SearchScrews()
    {
        Collider[] hits = Physics.OverlapSphere(
            Camera.main.transform.position,
            attractionRadius,
            screwLayer);

        foreach (Collider hit in hits)
        {
            Screw screw = hit.GetComponentInParent<Screw>();

            if (screw == null)
                continue;

            Vector3 direction = hit.transform.position - Camera.main.transform.position;

            float angle = Vector3.Angle(
                Camera.main.transform.forward,
                direction);

            if (angle > attractionAngle)
                continue;

            if (!currentAttractedScrews.Contains(screw))
                currentAttractedScrews.Add(screw);

            // El destino sigue siendo la punta del arma
            screw.StartAttraction(attractionPoint);
        }
    }

    private void TryStopAttractingScrews()
    {
        if (currentAttractedScrews.Count <= 0)
            return;

        foreach(Screw screw in currentAttractedScrews)
        {
            screw.StopAttraction();
        }

        currentAttractedScrews.Clear();
    }

    public void AddScrew(Screw screw)
    {
        if (currentAttractedScrews.Contains(screw))
            currentAttractedScrews.Remove(screw);

        screwAmount++;
    }

    public bool AcceptsScrews()
    {
        return absorbing;
    }

    private void OnDrawGizmos()
    {
        if (attractionPoint == null)
            return;

        Gizmos.color = Color.cyan;

        // Esfera de alcance
        Gizmos.DrawWireSphere(attractionPoint.position, attractionRadius);

        Vector3 forward = attractionPoint.forward;

        Quaternion leftRotation = Quaternion.AngleAxis(-attractionAngle, attractionPoint.up);
        Quaternion rightRotation = Quaternion.AngleAxis(attractionAngle, attractionPoint.up);

        Vector3 leftDirection = leftRotation * forward;
        Vector3 rightDirection = rightRotation * forward;

        // Límites del cono
        Gizmos.DrawLine(
            attractionPoint.position,
            attractionPoint.position + leftDirection * attractionRadius);

        Gizmos.DrawLine(
            attractionPoint.position,
            attractionPoint.position + rightDirection * attractionRadius);

        // Arco del cono
        const int segments = 30;

        Vector3 previousPoint = attractionPoint.position + leftDirection * attractionRadius;

        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;

            float angle = Mathf.Lerp(-attractionAngle, attractionAngle, t);

            Vector3 dir = Quaternion.AngleAxis(angle, attractionPoint.up) * forward;

            Vector3 point = attractionPoint.position + dir * attractionRadius;

            Gizmos.DrawLine(previousPoint, point);

            previousPoint = point;
        }
    }
}
