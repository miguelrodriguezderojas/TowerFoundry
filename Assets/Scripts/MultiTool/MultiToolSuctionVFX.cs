using UnityEngine;

/// <summary>Local-space, analytic helixes rendered by the existing collector ParticleSystem.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem))]
[DefaultExecutionOrder(100)]
public sealed class MultiToolSuctionVFX : MonoBehaviour
{
    [Header("Collector volume (fractions of gameplay range / cone)")]
    [Tooltip("Visible length as a fraction of the collector's spherical search radius.")]
    [SerializeField, Range(0.01f, 1f)] private float lengthFraction = 0.5f;
    [Tooltip("Fraction of the collection cone cross-section to show; keep narrow for first-person visibility.")]
    [SerializeField, Range(0.01f, 1f)] private float radiusFraction = 0.32f;
    [SerializeField, Min(0f)] private float finalRadius = 0.015f;
    [SerializeField, Min(0f)] private float absorptionOffset = 0.025f;

    [Header("Flow")]
    [SerializeField, Min(0f)] private float particlesPerSecond = 65f;
    [SerializeField, Range(8, 512)] private int maxParticles = 160;
    [SerializeField, Min(0.01f)] private float suctionSpeed = 3.5f;
    [Tooltip("Maximum transit duration in seconds. Longer paths accelerate to finish within this time.")]
    [SerializeField, Min(0.01f)] private float maxLifetime = 1.2f;
    [SerializeField] private float rotationSpeed = 540f;
    [SerializeField, Range(0f, 0.5f)] private float speedVariation = 0.2f;
    [SerializeField, Range(0f, 0.8f)] private float radiusVariation = 0.3f;

    [Header("Appearance")]
    [SerializeField, Min(0.001f)] private float particleSize = 0.025f;
    [SerializeField, Range(0f, 0.8f)] private float sizeVariation = 0.35f;
    [SerializeField] private Color particleColor = new Color(0.18f, 0.85f, 1f, 0.65f);
    [SerializeField, Range(0.01f, 0.5f)] private float fadeInFraction = 0.12f;
    [SerializeField, Range(0.01f, 0.5f)] private float fadeOutFraction = 0.18f;
    [SerializeField, Range(0f, 1f)] private float trailRatio = 0.3f;
    [SerializeField, Range(0.01f, 0.5f)] private float trailLifetime = 0.12f;
    [SerializeField, Range(0f, 1f)] private float trailWidth = 0.4f;

    private ParticleSystem system;
    private ParticleSystem.Particle[] particles;
    private Transform attractionPoint;
    private Transform view;
    private float length;
    private float outerRadius;
    private float emissionRemainder;
    private uint nextSeed = 1;
    private bool emitting;

    public void Configure(Transform origin, float collectionRadius, float collectionHalfAngle)
    {
        attractionPoint = origin;
        length = Mathf.Max(0.001f, collectionRadius * lengthFraction);
        // Range is spherical; clamp the cone cross-section to that same sphere.
        float coneRadius = length * Mathf.Tan(Mathf.Clamp(collectionHalfAngle, 0f, 89f) * Mathf.Deg2Rad);
        float sphereRadius = Mathf.Sqrt(Mathf.Max(0f, collectionRadius * collectionRadius - length * length));
        outerRadius = Mathf.Min(coneRadius, sphereRadius) * radiusFraction;
        Initialize();
    }

    private void Initialize()
    {
        if (system != null)
            return;

        system = GetComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particles = new ParticleSystem.Particle[maxParticles];
        var main = system.main;
        main.playOnAwake = false;
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.simulationSpeed = 1f;
        main.startSpeed = 0f;
        main.gravityModifier = 0f;
        main.maxParticles = maxParticles;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.stopAction = ParticleSystemStopAction.None;
        var emission = system.emission;
        emission.enabled = false; // Emit at the exact start of each analytic trajectory.
        var trails = system.trails;
        trails.enabled = trailRatio > 0f;
        trails.ratio = trailRatio;
        trails.lifetime = trailLifetime;
        trails.widthOverTrail = new ParticleSystem.MinMaxCurve(trailWidth, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        trails.worldSpace = false;
        trails.dieWithParticles = true;
        trails.sizeAffectsLifetime = false;
        trails.sizeAffectsWidth = true;
        trails.inheritParticleColor = true;
        trails.minVertexDistance = 0.025f;
    }

    public void Begin()
    {
        Initialize();
        if (emitting)
            return;
        Camera camera = Camera.main; // Resolve once per activation, never per particle/frame.
        view = camera != null ? camera.transform : null;
        FollowOrigin();
        emitting = true;
        emissionRemainder = 0f;
        system.Play(false);
    }

    public void End()
    {
        emitting = false;
        emissionRemainder = 0f;
        if (system != null)
            system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
    }

    private void OnDisable()
    {
        End();
        if (system != null)
            system.Clear(false);
    }

    private void LateUpdate()
    {
        Tick(Time.deltaTime);
    }

    private void Tick(float deltaTime)
    {
        if (system == null || (!emitting && system.particleCount == 0))
            return;

        FollowOrigin();
        if (emitting)
        {
            emissionRemainder += particlesPerSecond * deltaTime;
            int count = Mathf.Min(Mathf.FloorToInt(emissionRemainder), maxParticles - system.particleCount);
            emissionRemainder -= Mathf.Floor(emissionRemainder);
            for (int i = 0; i < count; i++)
            {
                uint seed = nextSeed++;
                float speed = suctionSpeed * Mathf.Lerp(1f - speedVariation, 1f + speedVariation, Random01(seed, 1));
                var emit = new ParticleSystem.EmitParams
                {
                    position = Position(seed, 0f, 0f),
                    velocity = Vector3.zero,
                    startLifetime = Mathf.Min(maxLifetime, length / Mathf.Max(0.01f, speed)),
                    startSize = particleSize * Mathf.Lerp(1f - sizeVariation, 1f + sizeVariation, Random01(seed, 2)),
                    startColor = particleColor,
                    randomSeed = seed,
                    applyShapeToPosition = false
                };
                system.Emit(emit, 1);
            }
        }

        int alive = system.GetParticles(particles);
        for (int i = 0; i < alive; i++)
        {
            float age = particles[i].startLifetime - particles[i].remainingLifetime;
            float progress = Mathf.Clamp01(age / particles[i].startLifetime);
            particles[i].position = Position(particles[i].randomSeed, progress, age);
            // Keep native integration from adding a second movement to the analytic path.
            particles[i].velocity = Vector3.zero;
            Color color = particleColor;
            color.a *= Mathf.SmoothStep(0f, 1f, progress / fadeInFraction) * Mathf.Clamp01((1f - progress) / fadeOutFraction);
            particles[i].startColor = color;
        }
        system.SetParticles(particles, alive);
    }

    private void FollowOrigin()
    {
        if (attractionPoint == null)
            return;
        // Detection follows camera.forward while the collection destination is the muzzle.
        Quaternion orientation = view != null ? view.rotation : attractionPoint.rotation;
        transform.SetPositionAndRotation(attractionPoint.position, orientation);
    }

    private Vector3 Position(uint seed, float progress, float age)
    {
        float radius = Mathf.Lerp(outerRadius * Mathf.Lerp(1f - radiusVariation, 1f, Random01(seed, 3)),
            Mathf.Min(finalRadius, outerRadius), progress);
        float phase = Random01(seed, 4) * Mathf.PI * 2f + age * rotationSpeed * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(phase) * radius, Mathf.Sin(phase) * radius,
            absorptionOffset + length * (1f - progress));
    }

    private static float Random01(uint seed, uint channel)
    {
        // Stable variation without storing per-particle objects or changing Unity's random state.
        uint hash = unchecked(seed * 747796405u + channel * 2891336453u);
        hash = unchecked((hash ^ (hash >> 16)) * 2246822519u);
        return (hash & 0x00ffffffu) / 16777216f;
    }
}
