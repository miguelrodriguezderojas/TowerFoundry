using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public static class ProjectileStatsFactory
{
    private static ProjectileBalanceConfig balanceConfig;

    public static void Initialize(ProjectileBalanceConfig config)
    {
        balanceConfig = config;
    }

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
            float power = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

            radius = balanceConfig.explosionRadius.Evaluate(power);
        }

        return radius;
    }

    private static float GetExplosionDamage(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float damage = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Explosion))
        {
            float power = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

            damage = balanceConfig.explosionDamage.Evaluate(power);
        }

        return damage;
    }

    private static float GetAoERadius(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float aoeRadius = 0f;

        if (projectileEffects.Contains(ProjectileEffect.AoE))
        {
            float power = turretStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();

            aoeRadius = balanceConfig.aoeRadius.Evaluate(power);
        }

        return aoeRadius;
    }

    private static float GetAoEDuration(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float aoeDuration = 0f;

        if (projectileEffects.Contains(ProjectileEffect.AoE))
        {
            aoeDuration = balanceConfig.aoeDuration;
        }

        return aoeDuration;
    }

    private static float GetSlow(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float slow = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Slow))
        {
            float power = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

            slow = balanceConfig.slow.Evaluate(power);
        }

        return slow;
    }

    private static float GetSlowDuration(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float slowDuration = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Slow))
        {
            slowDuration = balanceConfig.slowDuration;
        }

        return slowDuration;
    }

    private static float GetDoT(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float dot = 0f;

        if (projectileEffects.Contains(ProjectileEffect.DoT))
        {
            float power = turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue();

            dot = balanceConfig.dotDamage.Evaluate(power);
        }

        return dot;
    }

    private static float GetDoTDuration(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float dotDuration = 0f;

        if (projectileEffects.Contains(ProjectileEffect.DoT))
        {
            dotDuration = balanceConfig.dotDuration;
        }

        return dotDuration;
    }

    private static int GetSeekings(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        int seekings = 0;

        if (projectileEffects.Contains(ProjectileEffect.Seeking))
        {
            float power = Mathf.RoundToInt((turretStats.GetStatOfType(TurretStatType.ProjectilePower).GetCurrentFloatValue()) * 0.1f);

            seekings = Mathf.RoundToInt(balanceConfig.seekings.Evaluate(power));
        }

        return seekings;
    }

    private static float GetSeekingRadius(TurretStats turretStats, List<ProjectileEffect> projectileEffects)
    {
        float seekingRadius = 0f;

        if (projectileEffects.Contains(ProjectileEffect.Seeking))
        {
            float power = turretStats.GetStatOfType(TurretStatType.ProjectileSize).GetCurrentFloatValue();

            seekingRadius = balanceConfig.seekingRadius.Evaluate(power);
        }

        return seekingRadius;
    }
}
