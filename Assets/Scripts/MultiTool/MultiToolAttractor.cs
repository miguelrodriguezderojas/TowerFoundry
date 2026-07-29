using System.Collections.Generic;
using UnityEngine;

public class MultiToolAttractor
{
    private Transform attractionPoint;

    private float radius = 5;

    private float angle = 35;

    private float searchInterval = 0.1f;

    private LayerMask screwLayer;

    private readonly List<Screw> attracted = new();

    private bool active;

    private float nextSearch;

    public MultiToolAttractor(Transform attractionPoint, float radius, float angle, float searchInterval, LayerMask screwLayer)
    {
        this.attractionPoint = attractionPoint;
        this.radius = radius;
        this.angle = angle;
        this.searchInterval = searchInterval;
        this.screwLayer = screwLayer;
    }

    public void Tick()
    {
        if (!active)
            return;

        if (Time.time >= nextSearch)
        {
            Search();

            nextSearch = Time.time + searchInterval;
        }
    }

    public void Begin()
    {
        active = true;
    }

    public void End()
    {
        active = false;

        foreach (var screw in attracted)
            screw.StopAttraction();

        attracted.Clear();
    }

    private void Search()
    {
        Collider[] hits = Physics.OverlapSphere(
            Camera.main.transform.position,
            radius,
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

            if (angle > this.angle)
                continue;

            if (!attracted.Contains(screw))
                attracted.Add(screw);

            // El destino sigue siendo la punta del arma
            screw.StartAttraction(attractionPoint);
        }
    }

    public void TryRemoveAttractedScrew(Screw screw)
    {
        if (attracted.Contains(screw))
            attracted.Remove(screw);
    }

    public bool IsActive()
    {
        return active;
    }
}