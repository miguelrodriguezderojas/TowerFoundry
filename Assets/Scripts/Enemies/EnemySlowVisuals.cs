using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemySlowVisuals : MonoBehaviour
{
    [SerializeField] private EnemySlowVisualSettings settings;

    private EnemyMovement movement;
    private EnemyFrostOverlay frost;
    private ParticleSystem ice;
    private float targetOpacity;
    private float opacity;
    private bool slowed;

    public void Bind(EnemyMovement source)
    {
        ResetForPool();
        if (settings == null) settings = Resources.Load<EnemySlowVisualSettings>("EnemySlowVisualSettings");
        if (settings == null || settings.frostMaterial == null || settings.particleMaterial == null)
        {
            Debug.LogWarning("Enemy slow visuals need EnemySlowVisualSettings and both materials.", this);
            return;
        }

        movement = source;
        movement.SlowChanged += OnSlowChanged;
        OnSlowChanged(movement.SlowPercent);
    }

    private void OnSlowChanged(float percent)
    {
        bool wasSlowed = slowed;
        slowed = percent > 0f;
        if (slowed && frost == null) CreateVisuals();
        if (ice == null) return;
        // Every active slow must be clearly readable, including the weakest one.
        targetOpacity = slowed ? settings.frostOpacity : 0f;
        var emission = ice.emission;
        emission.rateOverTime = slowed ? settings.particlesPerSecond : 0f;
        if (slowed && !wasSlowed)
        {
            ice.Play();
            ice.Emit(settings.applicationBurst);
        }
        else if (!slowed && wasSlowed)
        {
            ice.Emit(settings.thawBurst);
            ice.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void LateUpdate()
    {
        if (frost == null || (opacity <= 0f && targetOpacity <= 0f)) return;
        float duration = slowed ? settings.appearDuration : settings.disappearDuration;
        float step = settings.frostOpacity * Time.deltaTime / Mathf.Max(0.01f, duration);
        opacity = Mathf.MoveTowards(opacity, targetOpacity, step);
        frost.SetOpacity(opacity);
    }

    public void ResetForPool()
    {
        if (movement != null) movement.SlowChanged -= OnSlowChanged;
        movement = null;
        slowed = false;
        opacity = targetOpacity = 0f;
        frost?.SetOpacity(0f);
        if (ice != null)
        {
            var emission = ice.emission;
            emission.rateOverTime = 0f;
            ice.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void OnDisable() => ResetForPool();

    private void CreateVisuals()
    {
        // Created on the first slow, then reused for the lifetime of this pooled enemy.
        // Capture the body bounds before adding our own visual children.
        var renderers = GetComponentsInChildren<Renderer>(true);
        var bounds = new Bounds(transform.position, Vector3.one * 0.5f);
        bool hasBounds = false;
        foreach (var renderer in renderers)
        {
            if (!(renderer is MeshRenderer) && !(renderer is SkinnedMeshRenderer)) continue;
            if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
            else bounds.Encapsulate(renderer.bounds);
        }
        frost = new EnemyFrostOverlay(transform, settings.frostMaterial);
        ice = CreateIceParticles(bounds);
    }

    private ParticleSystem CreateIceParticles(Bounds bounds)
    {
        var child = new GameObject("Slow Ice Fragments");
        child.layer = gameObject.layer;
        child.transform.SetParent(transform, false);
        child.transform.position = bounds.center;
        var particles = child.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // World simulation leaves a short trail instead of dragging emitted ice with the enemy.
        var main = particles.main;
        main.playOnAwake = false;
        main.loop = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = settings.maxParticles;
        main.startLifetime = settings.particleLifetime;
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(settings.particleSize * 0.6f, settings.particleSize);
        main.startColor = settings.particleColor;
        main.gravityModifier = 0.15f;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI);

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        Vector3 worldSize = bounds.size * 0.8f;
        Vector3 scale = transform.lossyScale;
        shape.scale = new Vector3(worldSize.x / Mathf.Max(0.001f, Mathf.Abs(scale.x)),
            worldSize.y / Mathf.Max(0.001f, Mathf.Abs(scale.y)),
            worldSize.z / Mathf.Max(0.001f, Mathf.Abs(scale.z)));
        var emission = particles.emission;
        emission.rateOverTime = 0f;
        var color = particles.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = settings.particleMaterial;
        return particles;
    }
}
