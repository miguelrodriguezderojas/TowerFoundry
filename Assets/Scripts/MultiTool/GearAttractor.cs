using System.Collections.Generic;
using UnityEngine;

public class GearAttractor
{
    private Transform attractionPoint;

    private float radius = 5;

    private float angle = 35;

    private float searchInterval = 0.1f;

    private LayerMask gearLayer;

    private readonly List<Gear> attracted = new();

    private bool active;

    private float nextSearch;

    public GearAttractor(Transform attractionPoint, float radius, float angle, float searchInterval, LayerMask screwLayer)
    {
        this.attractionPoint = attractionPoint;
        this.radius = radius;
        this.angle = angle;
        this.searchInterval = searchInterval;
        this.gearLayer = screwLayer;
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
            gearLayer);

        foreach (Collider hit in hits)
        {
            Gear gear = hit.GetComponentInParent<Gear>();

            if (gear == null)
                continue;

            Vector3 direction = hit.transform.position - Camera.main.transform.position;

            float angle = Vector3.Angle(
                Camera.main.transform.forward,
                direction);

            if (angle > this.angle)
                continue;

            if (!attracted.Contains(gear))
                attracted.Add(gear);

            // El destino sigue siendo la punta del arma
            gear.StartAttraction(attractionPoint);
        }
    }

    public void TryRemoveAttractedGear(Gear gear)
    {
        if (attracted.Contains(gear))
            attracted.Remove(gear);
    }

    public bool IsActive()
    {
        return active;
    }
}