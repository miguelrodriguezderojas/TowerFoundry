using System;
using System.Collections.Generic;
using UnityEngine;

// Queries the physical shape along an entire step, independently of trigger callbacks.
public class ProjectileHitter : MonoBehaviour
{

    public event Action<ProjectileHitData> OnProjectileHit;

    private void OnTriggerEnter(Collider other)
    {
        ProjectileHitData hitData = new ProjectileHitData();

        Enemy enemy = other.transform.parent.GetComponent<Enemy>();

        hitData.Enemy = enemy;

        Vector3 collisionPoint = other.ClosestPoint(transform.position);

        hitData.ImpactPoint = collisionPoint;

        Vector3 collisionNormal = transform.position - collisionPoint;

        hitData.ImpactNormal = collisionNormal;

        OnProjectileHit.Invoke(hitData);
    }
}

public struct ProjectileHitData
{
    public Enemy Enemy;

    public Vector3 ImpactPoint;

    public Vector3 ImpactNormal;
}