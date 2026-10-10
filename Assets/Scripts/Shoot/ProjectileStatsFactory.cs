using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class ProjectileStatsFactory
{
    public static ProjectileStats GetProjectileStats(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        ProjectileStats fireStats = new ProjectileStats();

        fireStats.projectileSpeed = GetProjectileSpeed(turretStats, projectileEffects);

        fireStats.directDamage = GetDirectDamage(turretStats, projectileEffects);

        fireStats.explosionRadius = GetExplosionRadius(turretStats, projectileEffects);

        fireStats.explosionDamage = GetExplosionDamage(turretStats, projectileEffects);

        fireStats.aoeRadius = GetAoERadius(turretStats, projectileEffects);

        fireStats.aoeDuration = GetAoEDuration(turretStats, projectileEffects);

        fireStats.slow = GetSlow(turretStats, projectileEffects);

        fireStats.slowDuration = GetSlowDuration(turretStats, projectileEffects);

        fireStats.dot = GetDoT(turretStats, projectileEffects);

        fireStats.dotDuration= GetDoTDuration(turretStats, projectileEffects);

        fireStats.seekings = GetSeekings(turretStats, projectileEffects);

        fireStats.seekingsRadius = GetSeekingRadius(turretStats, projectileEffects);

        return fireStats;
    } 

    private static float GetProjectileSpeed(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        return turretStats.GetStatOfType(TurretStatType.ProjectileSpeed).GetCurrentFloatValue();
    }

    private static float GetDirectDamage(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        return turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();
    }

    private static float GetExplosionRadius(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float radius = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Explosion))
        {
            //radius = turretStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();
            radius = 1f;
        }

        return radius;
    }

    private static float GetExplosionDamage(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float damage = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Explosion))
        {
            damage = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();
        }

        return damage;
    }

    private static float GetAoERadius(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float aoeRadius = 0f;

        if (projectileEffects.Contains(ProjectileEffect.AoE))
        {
            aoeRadius = turretStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();
        }

        return aoeRadius;
    }

    private static float GetAoEDuration(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float aoeDuration = 0f;

        if (projectileEffects.Contains(ProjectileEffect.AoE))
        {
            aoeDuration = 5f;
        }

        return aoeDuration;
    }

    private static float GetSlow(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float slow = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Slow))
        {
            slow = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();
        }

        return slow;
    }

    private static float GetSlowDuration(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float slowDuration = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Slow))
        {
            slowDuration = 5f;
        }

        return slowDuration;
    }

    private static float GetDoT(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float dot = 0f;

        if (projectileEffects.Contains(ProjectileEffect.DoT))
        {
            dot = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();
        }

        return dot;
    }

    private static float GetDoTDuration(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float dotDuration = 0f;

        if (projectileEffects.Contains(ProjectileEffect.DoT))
        {
            dotDuration = 5f;
        }

        return dotDuration;
    }

    private static int GetSeekings(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        int seekings = 0;

        if (projectileEffects.Contains(ProjectileEffect.Seeking))
        {
            //seekings = Mathf.RoundToInt((turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue()) * 0.1f);
            seekings = 5;
        }

        return seekings;
    }

    private static float GetSeekingRadius(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float seekingRadius = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Seeking))
        {
            seekingRadius = turretStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();
        }

        return seekingRadius;
    }
}
