using UnityEngine;

public sealed class PooledParticleEffect : MonoBehaviour
{
    private ParticleSystem[] particles;
    private TrailRenderer[] trails;
    private Vector3 originalScale;

    public void Configure()
    {
        originalScale = transform.localScale;
        particles = GetComponentsInChildren<ParticleSystem>(true);
        trails = GetComponentsInChildren<TrailRenderer>(true);
        foreach (var destroyer in GetComponentsInChildren<DestroyAfterParticle>(true))
            destroyer.enabled = false;
        foreach (var particle in particles)
        {
            var main = particle.main;
            main.playOnAwake = false;
            main.stopAction = ParticleSystemStopAction.None;
            // One-shot effects must finish, including legacy looping children.
            main.loop = false;
        }
        ResetForPool();
    }

    public void Play(Vector3 position, Quaternion rotation, float scaleMultiplier)
    {
        Play(position, rotation, originalScale * scaleMultiplier);
    }

    public void Play(Vector3 position, Quaternion rotation, Vector3 localScale)
    {
        transform.SetPositionAndRotation(position, rotation);
        transform.localScale = localScale;
        gameObject.SetActive(true);
        foreach (var trail in trails) trail.Clear();
        foreach (var particle in particles)
            if (particle.gameObject.activeInHierarchy) particle.Play(false);
    }

    public bool IsAlive()
    {
        foreach (var particle in particles)
            if (particle.gameObject.activeInHierarchy && particle.IsAlive(false)) return true;
        return false;
    }

    public void ResetForPool()
    {
        foreach (var particle in particles)
            particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        foreach (var trail in trails) trail.Clear();
        gameObject.SetActive(false);
        transform.localScale = originalScale;
    }
}
