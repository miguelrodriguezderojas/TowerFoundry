using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class AreaOfEffectTests
{
    private GameObject instance;
    private GameObject floor;

    [TearDown]
    public void TearDown()
    {
        if (instance != null) Object.DestroyImmediate(instance);
        if (floor != null) Object.DestroyImmediate(floor);
    }

    [TestCase(0.75f)]
    [TestCase(3.5f)]
    public void ImpactAboveFloorUsesConfiguredRadiusForColliderAndProjection(float radius)
    {
        floor = new GameObject("AoE test floor", typeof(BoxCollider));
        floor.layer = LayerMask.NameToLayer("Floor");
        floor.transform.position = new Vector3(10000f, -0.5f, 10000f);
        floor.GetComponent<BoxCollider>().size = new Vector3(20f, 1f, 20f);
        Physics.SyncTransforms();

        instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Projectiles/AreaOfEffect.prefab"));
        instance.transform.position = new Vector3(10000f, 1.5f, 10000f);
        instance.GetComponent<AreaOfEffect>().InitializeAoE(new AoEStats { AoERadius = radius, AoEDuration = 4f });
        Assert.That(instance.transform.position.y, Is.EqualTo(0f).Within(0.001f));
        Assert.That(instance.GetComponentInChildren<SphereCollider>().radius, Is.EqualTo(radius).Within(0.001f));
        var projector = instance.GetComponentInChildren<DecalProjector>();
        Assert.That(projector.size.x, Is.EqualTo(radius * 2f).Within(0.001f));
        Assert.That(projector.size.y, Is.EqualTo(radius * 2f).Within(0.001f));
        Assert.That((uint)projector.renderingLayerMask, Is.EqualTo(1u << 8));
        Assert.That(projector.IsValid(), Is.True);
        Assert.That(ShaderUtil.ShaderHasError(projector.material.shader), Is.False);
    }

    [Test]
    public void ExpirationDisablesDamageBeforeVisualTailFinishes()
    {
        instance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Projectiles/AreaOfEffect.prefab"));
        instance.transform.position = new Vector3(10000f, 10f, 10000f);
        var area = instance.GetComponent<AreaOfEffect>();
        area.InitializeAoE(new AoEStats { AoERadius = 2f, AoEDuration = 10f });
        typeof(AreaOfEffect).GetField("elapsed", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(area, 10f);
        typeof(AreaOfEffect).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(area, null);
        Assert.That(instance.GetComponentInChildren<SphereCollider>().enabled, Is.False);
        var particles = instance.transform.Find("Ground VFX/Perimeter Sparks").GetComponent<ParticleSystem>();
        Assert.That(particles.isEmitting, Is.False);
        Assert.That(instance.GetComponentInChildren<DecalProjector>().enabled, Is.True);
    }

    [Test]
    public void ProjectileKeepsRadiusIndependentOfDuration()
    {
        instance = new GameObject("AoE projectile stats test");
        var projectile = instance.AddComponent<Projectile>();
        var stats = new ProjectileStats { aoeRadius = 2.5f, aoeDuration = 7f };
        var runtime = (ProjectileStatsRuntime)typeof(Projectile).GetMethod("InitializeRuntimeStats",
            BindingFlags.NonPublic | BindingFlags.Instance).Invoke(projectile, new object[] { stats });
        Assert.That(runtime.aoeRadius, Is.EqualTo(2.5f));
        Assert.That(runtime.aoeDuration, Is.EqualTo(7f));
    }
}
