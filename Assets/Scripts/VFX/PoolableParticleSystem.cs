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

    public void Play(Transform playTransform)
    {
        if(playTransform != null)
        {
            transform.SetPositionAndRotation(playTransform.position, playTransform.rotation);
            transform.localScale = playTransform.transform.localScale;
        }

        gameObject.SetActive(true);

        mainParticleSystem.Play(true);
    }
}
