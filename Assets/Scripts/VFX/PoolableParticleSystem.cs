using UnityEditor;
using UnityEngine;

public class PoolableParticleSystem : MonoBehaviour, IPoolablePrefab
{
    [SerializeField]
    private ParticleSystem mainParticleSystem;

    private PrefabPool prefabPool;

    private void Update()
    {
        if (!mainParticleSystem.IsAlive(true))
        {
            prefabPool.Return(this);
        }
    }

    public void InitializePool(PrefabPool prefabPool)
    {
        this.prefabPool = prefabPool;
    }

    public void OnRent()
    {
        return;
    }

    public void OnReturn()
    {
        mainParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        gameObject.SetActive(false);
    }

    public void Play(Vector3 position, Quaternion rotation, Vector3 scale)
    {
        transform.SetPositionAndRotation(position, rotation);
        transform.localScale = scale;

        gameObject.SetActive(true);

        mainParticleSystem.Play(true);
    }
}
