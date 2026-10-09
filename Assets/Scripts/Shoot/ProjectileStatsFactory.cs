using System.Collections.Generic;
using UnityEngine;

public static class ProjectileStatsFactory
{
    public static ProjectileStats GetProjectileStats(TurretStats turretsStats, List<ProjectileEffect> projectileEffects)
    {
        ProjectileStats fireStats = new ProjectileStats();

        fireStats.projectileSpeed = turretsStats.GetStatOfType(TurretStatType.ProjectileSpeed).GetCurrentFloatValue();

        fireStats.directDamage = turretsStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

        fireStats.explosionRadius = turretsStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();

        fireStats.explosionDamage = turretsStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

        fireStats.aoeRadius = turretsStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();

        fireStats.aoeDuration = 5f;

        fireStats.slow = turretsStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

        fireStats.slowDuration = 5f;

        fireStats.dot = turretsStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

        fireStats.dotDuration= 5f;

        fireStats.seekings = Mathf.RoundToInt((turretsStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue()) * 0.1f);

        fireStats.seekingsRadius = fireStats.explosionRadius = turretsStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();

        return fireStats;
    } 

}
