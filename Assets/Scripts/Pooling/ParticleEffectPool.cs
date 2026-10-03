using System.Collections.Generic;
using UnityEngine;

// Impacts, explosions and enemy death effects share a pool for each prefab in the current scene.
public sealed class ParticleEffectPool : MonoBehaviour
{
    private static readonly Dictionary<GameObject, ParticleEffectPool> pools = new();
    private readonly Queue<PooledParticleEffect> available = new();
    private readonly List<PooledParticleEffect> active = new();
    private GameObject prefab;
    private Transform staging;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPools() => pools.Clear();

    public static void Play(GameObject prefab, Vector3 position, Quaternion rotation, float scaleMultiplier = 1f)
    {
        if (prefab == null) return;
        Play(prefab, position, rotation, prefab.transform.localScale * scaleMultiplier);
    }

    // Death effects use the origin's exact scale, which may differ on each axis.
    public static void Play(GameObject prefab, Vector3 position, Quaternion rotation, Vector3 localScale)
    {
        if (prefab == null) return;
        if (!pools.TryGetValue(prefab, out var pool) || pool == null)
        {
            var root = new GameObject($"{prefab.name} VFX Pool");
            if (PoolingManager.Instance != null)
                root.transform.SetParent(PoolingManager.Instance.GetImpactAndExplosionVFXPoolsParent(), false);
            pool = root.AddComponent<ParticleEffectPool>();
            pool.prefab = prefab;
            var inactiveRoot = new GameObject("Inactive staging");
            inactiveRoot.SetActive(false);
            inactiveRoot.transform.SetParent(root.transform, false);
            pool.staging = inactiveRoot.transform;
            pools[prefab] = pool;
        }
        var effect = pool.available.Count > 0 ? pool.available.Dequeue() : pool.CreateInstance();
        pool.active.Add(effect);
        effect.Play(position, rotation, localScale);
    }

    private PooledParticleEffect CreateInstance()
    {
        // Configure before activation so legacy destruction scripts cannot run.
        var instance = Instantiate(prefab, staging);
        instance.SetActive(false);
        var effect = instance.GetComponent<PooledParticleEffect>();
        if (effect == null) effect = instance.AddComponent<PooledParticleEffect>();
        effect.Configure();
        instance.transform.SetParent(transform, false);
        return effect;
    }

    private void LateUpdate()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            var effect = active[i];
            if (effect == null || !effect.IsAlive()) ReturnEffect(effect, i);
        }
    }

    private void ReturnEffect(PooledParticleEffect effect, int index)
    {
        int last = active.Count - 1;
        if (index != last)
        {
            active[index] = active[last];
        }
        active.RemoveAt(last);
        if (effect == null) return;
        effect.ResetForPool();
        available.Enqueue(effect);
    }

    private void OnDestroy()
    {
        if (prefab != null && pools.TryGetValue(prefab, out var pool) && pool == this)
            pools.Remove(prefab);
    }
}
