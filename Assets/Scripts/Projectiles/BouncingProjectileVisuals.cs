using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Reusable bounce effects. The detached root lets the last trail fade after pooling.</summary>
[DisallowMultipleComponent]
public sealed class BouncingProjectileVisuals : MonoBehaviour
{
    [SerializeField] private Material trailMaterial;
    [SerializeField] private Material glowMaterial;
    [SerializeField, ColorUsage(true, true)] private Color bounceColor = new(0.15f, 1.4f, 2f, 1f);
    [SerializeField, Min(0.01f)] private float trailDuration = 0.35f;
    [SerializeField, Min(0.01f)] private float trailWidth = 0.12f;
    [SerializeField, Min(0.01f)] private float pulseRadius = 0.3f;
    [SerializeField, Min(0.01f)] private float departureSize = 0.65f;

    private const int RingSegments = 40;
    private GameObject effectsRoot;
    private TrailRenderer trail;
    private LineRenderer pulse;
    private ParticleSystem sparks;
    private Camera viewCamera;
    private bool flightActive;
    private bool charging;
    private float chargeStarted;
    private float chargeDuration;

    public void BeginFlight(bool hasBounces)
    {
        EndFlight();
        if (!hasBounces || trailMaterial == null || glowMaterial == null)
            return;

        EnsureEffects();
        effectsRoot.transform.position = transform.position;
        // A pooled projectile may be reused at a completely different muzzle position.
        trail.Clear();
        sparks.Clear(true);
        trail.emitting = true;
        flightActive = true;
    }

    public void BeginCharge(float duration)
    {
        if (!flightActive)
            return;

        charging = true;
        chargeStarted = Time.time;
        chargeDuration = Mathf.Max(0.001f, duration);
        viewCamera = Camera.main;
        UpdateCharge();
        pulse.enabled = true;
    }

    public void PlayDeparture()
    {
        if (!flightActive)
            return;

        charging = false;
        pulse.enabled = false;
        sparks.Play(true);
        // World-space particles remain at the bounce while the projectile leaves.
        EmitSpark(transform.position, Vector3.zero, departureSize, 0.14f, Color.white);
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 2f / 8f;
            Vector3 outward = transform.right * Mathf.Cos(angle) + transform.up * Mathf.Sin(angle);
            EmitSpark(transform.position, outward * 1.8f + transform.forward * 1.2f,
                departureSize * 0.16f, 0.18f, bounceColor);
        }
    }

    private void LateUpdate()
    {
        if (!flightActive)
            return;

        effectsRoot.transform.position = transform.position;
        if (charging)
            UpdateCharge();
    }

    private void UpdateCharge()
    {
        float progress = Mathf.Clamp01((Time.time - chargeStarted) / chargeDuration);
        float radius = Mathf.Lerp(pulseRadius, pulseRadius * 0.22f, progress);
        Vector3 right = viewCamera != null ? viewCamera.transform.right : Vector3.right;
        Vector3 up = viewCamera != null ? viewCamera.transform.up : Vector3.up;
        Vector3 center = transform.position;
        for (int i = 0; i < RingSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / RingSegments;
            pulse.SetPosition(i, center + (right * Mathf.Cos(angle) + up * Mathf.Sin(angle)) * radius);
        }

        Color color = Color.Lerp(bounceColor * 0.45f, Color.white * 2f, progress);
        color.a = 1f;
        pulse.startColor = pulse.endColor = color;
        pulse.widthMultiplier = Mathf.Lerp(0.035f, 0.09f, progress);
    }

    private void EnsureEffects()
    {
        if (effectsRoot != null)
            return;

        effectsRoot = new GameObject($"{name} Bounce Effects");
        effectsRoot.layer = gameObject.layer;
        // Keep world units independent of the projectile mesh scale, and preserve the tail on return.
        trail = effectsRoot.AddComponent<TrailRenderer>();
        trail.sharedMaterial = trailMaterial;
        trail.time = trailDuration;
        trail.minVertexDistance = 0.04f;
        trail.widthMultiplier = trailWidth;
        trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        trail.colorGradient = FadeGradient(bounceColor);
        trail.numCornerVertices = 3;
        trail.numCapVertices = 3;
        trail.textureMode = LineTextureMode.Stretch;
        trail.emitting = false;
        ConfigureRenderer(trail);

        var ring = new GameObject("Charge Pulse");
        ring.layer = gameObject.layer;
        ring.transform.SetParent(effectsRoot.transform, false);
        pulse = ring.AddComponent<LineRenderer>();
        pulse.sharedMaterial = trailMaterial;
        pulse.positionCount = RingSegments;
        pulse.useWorldSpace = true;
        pulse.loop = true;
        pulse.numCornerVertices = 2;
        pulse.enabled = false;
        ConfigureRenderer(pulse);

        var burst = new GameObject("Departure Flash");
        burst.layer = gameObject.layer;
        burst.transform.SetParent(effectsRoot.transform, false);
        sparks = burst.AddComponent<ParticleSystem>();
        sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = sparks.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 64;
        main.startSpeed = 0f;
        var emission = sparks.emission;
        emission.enabled = false;
        var shape = sparks.shape;
        shape.enabled = false;
        var size = sparks.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.4f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0f)));
        var colorOverLifetime = sparks.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = FadeGradient(Color.white);
        var renderer = sparks.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = glowMaterial;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        ConfigureRenderer(renderer);
    }

    private void EmitSpark(Vector3 position, Vector3 velocity, float size, float lifetime, Color color)
    {
        sparks.Emit(new ParticleSystem.EmitParams
        {
            position = position,
            velocity = velocity,
            startSize = size,
            startLifetime = lifetime,
            startColor = color
        }, 1);
    }

    private static Gradient FadeGradient(Color color)
    {
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        return gradient;
    }

    private static void ConfigureRenderer(Renderer renderer)
    {
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }

    private void EndFlight()
    {
        flightActive = false;
        charging = false;
        if (trail != null)
            trail.emitting = false;
        if (pulse != null)
            pulse.enabled = false;
        if (sparks != null)
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void OnDisable() => EndFlight();

    private void OnDestroy()
    {
        if (effectsRoot != null)
            Destroy(effectsRoot);
    }
}
