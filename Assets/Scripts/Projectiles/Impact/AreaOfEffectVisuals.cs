using UnityEngine;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class AreaOfEffectVisuals : MonoBehaviour
{
    [SerializeField] private DecalProjector groundProjector;
    [SerializeField] private ParticleSystem perimeterParticles;
    [SerializeField] private ParticleSystem impactWave;
    [SerializeField, Min(0.1f)] private float previewRadius = 2f;
    [SerializeField, Min(0.1f)] private float projectionDepth = 3f;

    private void OnEnable()
    {
        if (!Application.isPlaying)
            Configure(previewRadius);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
            Configure(previewRadius);
    }

    private void Configure(float radius)
    {
        if (groundProjector != null)
        {
            // Vertical projection preserves a circular footprint on uneven ground.
            groundProjector.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            float depth = Mathf.Max(projectionDepth, radius * 2f);
            groundProjector.size = new Vector3(radius * 2f, radius * 2f, depth);
            groundProjector.pivot = Vector3.zero;
            groundProjector.fadeFactor = 1f;
        }
        if (perimeterParticles != null)
        {
            var shape = perimeterParticles.shape;
            Vector3 scale = perimeterParticles.transform.lossyScale;
            shape.radius = radius / Mathf.Max(0.001f, Mathf.Abs(scale.x));
            var emission = perimeterParticles.emission;
            emission.rateOverTime = Mathf.Clamp(radius * 14f, 12f, 100f);
        }
        if (impactWave != null)
        {
            var main = impactWave.main;
            main.startSize = radius * 2f;
        }
    }

    public void Play(float radius)
    {
        Configure(radius);
        if (perimeterParticles != null)
            perimeterParticles.Play(true);
        if (impactWave != null)
            impactWave.Play(true);
        SetOpacity(0f);
    }

    public void StopEmitting()
    {
        if (perimeterParticles != null)
            perimeterParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void SetOpacity(float opacity)
    {
        if (groundProjector != null)
            groundProjector.fadeFactor = opacity * (0.94f + 0.06f * Mathf.Sin(Time.time * 3f));
    }
}
