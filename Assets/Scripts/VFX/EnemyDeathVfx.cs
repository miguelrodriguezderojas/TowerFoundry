using UnityEditor;
using UnityEngine;

public class EnemyDeathVfx : MonoBehaviour, IPoolablePrefab
{
    [SerializeField]
    private ParticleSystem deathParticlesSystem;

    private PrefabPool deathParticlesPool;

    private void Update()
    {
        if (!deathParticlesSystem.IsAlive(true))
        {
            deathParticlesPool.Return(this);
        }
    }

    public void InitializePool(PrefabPool prefabPool)
    {
        deathParticlesPool = prefabPool;
    }

    public void OnRent()
    {
        return;
    }

    public void OnReturn()
    {
        deathParticlesSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        gameObject.SetActive(false);
    }

    public void Play(Transform deathParticlesOrigin)
    {
        transform.SetPositionAndRotation(deathParticlesOrigin.position, deathParticlesOrigin.rotation);
        transform.localScale = deathParticlesOrigin.transform.localScale;

        gameObject.SetActive(true);

        deathParticlesSystem.Play(true);
    }
}
