using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class Explosion : MonoBehaviour
{
    private ExplosionStats stats;

    private readonly List<Enemy> enemiesBuffer = new();

    [Header("Explosion VFX")]
    [SerializeField] private List<ExplosionVfxRange> explosionVfxRanges = new();

    public void Initialize(ExplosionStats explosionStats)
    {
        stats = explosionStats;
    }

    public List<Enemy> Explote()
    {
        CreateExplosionVfx();

        return GetEnemiesInExplosion();
    }

    private List<Enemy> GetEnemiesInExplosion()
    {
        EnemiesFinder.GetEnemiesInRadius(transform.position, stats.ExplosionRadius, LayerMaskUtilities.GetLayerMaskFromName("Enemy"), enemiesBuffer);

        return enemiesBuffer;
    }

    private void CreateExplosionVfx()
    {
        ParticleSystem selectedVfx = GetExplosionVfx(stats.ExplosionRadius);

        if (selectedVfx == null)
            return;

        selectedVfx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        selectedVfx.Clear(true);

        selectedVfx.transform.localScale = Vector3.one * stats.ExplosionRadius;

        selectedVfx.gameObject.SetActive(true);

        selectedVfx.Play(true);

    }

    private ParticleSystem GetExplosionVfx(float radius)
    {
        foreach (ExplosionVfxRange explosionVfxRange in explosionVfxRanges)
        {
            if (radius <= explosionVfxRange.maxRadius)
                return explosionVfxRange.vfx;
        }

        return explosionVfxRanges.LastOrDefault().vfx;
    }
}

[Serializable]
public class ExplosionVfxRange
{
    public float maxRadius;
    public ParticleSystem vfx;
}