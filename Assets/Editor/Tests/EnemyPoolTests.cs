using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPoolTests
{
    private GameObject root;
    private EnemyManager previousManager;
    private AttackableTargetManager previousTargets;
    private EnemyManager manager;
    private EnemyDefinition definition;
    private NavMeshData navMesh;
    private NavMeshDataInstance navMeshInstance;
    private readonly Vector3 origin = new(10000f, 0f, 10000f);

    [SetUp]
    public void SetUp()
    {
        previousManager = EnemyManager.Instance;
        previousTargets = AttackableTargetManager.Instance;
        root = new GameObject("Enemy pooling test");
        manager = root.AddComponent<EnemyManager>();
        EnemyManager.Instance = manager;
        AttackableTargetManager.Instance = null;
        var sources = new List<NavMeshBuildSource>
        {
            new()
            {
                shape = NavMeshBuildSourceShape.Box,
                size = new Vector3(30f, 1f, 30f),
                transform = Matrix4x4.TRS(origin - Vector3.up * 0.5f, Quaternion.identity, Vector3.one)
            }
        };
        navMesh = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByIndex(0), sources,
            new Bounds(origin, new Vector3(40f, 10f, 40f)), Vector3.zero, Quaternion.identity);
        navMeshInstance = NavMesh.AddNavMeshData(navMesh);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(root);
        if (definition != null) Object.DestroyImmediate(definition);
        navMeshInstance.Remove();
        if (navMesh != null) Object.DestroyImmediate(navMesh);
        EnemyManager.Instance = previousManager;
        AttackableTargetManager.Instance = previousTargets;
    }

    [TestCase("ScoutEnemy")]
    [TestCase("RollingEnemy")]
    [TestCase("CrabEnemy")]
    public void DeathReturnsSameInstanceWithFreshState(string assetName)
    {
        definition = Object.Instantiate(AssetDatabase.LoadAssetAtPath<EnemyDefinition>(
            $"Assets/Scripts/Enemies/Definitions/{assetName}.asset"));
        var pool = EnemyPool.Create(definition.prefab, root.transform);
        var enemy = pool.GetEnemy(origin, Quaternion.identity);
        // Keep the test independent from the game's gear and VFX managers.
        SetField(enemy, "gearSpawner", null);
        SetField(enemy, "deathParticlesPrefab", null);
        int registrations = 0, removals = 0, deaths = 0;
        manager.OnEnemyRegistered += _ => registrations++;
        manager.OnEnemyUnregistered += _ => removals++;
        enemy.OnDead += () => deaths++;
        enemy.Initialize(definition, SpawnDirection.North);
        Assert.That(manager.AliveCount, Is.EqualTo(1));
        enemy.StopMovement(100f);
        enemy.SlowMovement(0.9f, 100f);
        enemy.TakeDamageOverTime(new DamageOverTime { DamagePerSecond = 10f, RemainingTime = 100f });
        SetField(enemy, "attackTimer", 100f);
        SetField(enemy, "nextLogicUpdate", float.MaxValue);
        enemy.TakeDamage(definition.maxHealth);
        Assert.That(enemy.gameObject.activeSelf, Is.False);
        Assert.That(manager.AliveCount, Is.Zero);
        Assert.That(pool.ActiveCount, Is.Zero);
        Assert.That(pool.AvailableCount, Is.EqualTo(1));
        pool.ReturnEnemy(enemy);
        Assert.That(pool.AvailableCount, Is.EqualTo(1), "Double returns must not duplicate entries.");

        var reused = pool.GetEnemy(origin + Vector3.right, Quaternion.identity);
        Assert.That(reused, Is.SameAs(enemy));
        reused.Initialize(definition, SpawnDirection.South);
        Assert.That(reused.IsAlive, Is.True);
        Assert.That(reused.CurrentHealth, Is.EqualTo(definition.maxHealth));
        Assert.That(reused.spawnDirection, Is.EqualTo(SpawnDirection.South));
        Assert.That(reused.CurrentTarget, Is.Null);
        Assert.That(reused.State, Is.EqualTo(EnemyState.Idle));
        Assert.That(GetField<float>(reused, "attackTimer"), Is.Zero);
        Assert.That(GetField<float>(reused, "nextLogicUpdate"), Is.Zero);
        Assert.That(GetField<EnemyMovement>(reused, "movement").IsStunned, Is.False);
        GetField<EnemyMovement>(reused, "movement").Update(Time.time);
        Assert.That(reused.GetComponent<NavMeshAgent>().speed, Is.EqualTo(definition.moveSpeed));
        GetField<EnemyHealth>(reused, "health").Update(1f);
        Assert.That(reused.CurrentHealth, Is.EqualTo(definition.maxHealth), "Old DoT must not survive reuse.");
        reused.TakeDamage(definition.maxHealth);
        Assert.That(registrations, Is.EqualTo(2));
        Assert.That(removals, Is.EqualTo(2));
        Assert.That(deaths, Is.EqualTo(2));

        var first = pool.GetEnemy(origin, Quaternion.identity);
        var second = pool.GetEnemy(origin, Quaternion.identity);
        Assert.That(second, Is.Not.SameAs(first), "An exhausted pool must grow.");
        first.Initialize(definition, SpawnDirection.North);
        second.Initialize(definition, SpawnDirection.South);
        first.Despawn();
        second.Despawn();
        Assert.That(manager.AliveCount, Is.Zero);
        Assert.That(pool.AvailableCount, Is.EqualTo(2));
    }

    private static void SetField(Enemy enemy, string name, object value) =>
        typeof(Enemy).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(enemy, value);

    private static T GetField<T>(Enemy enemy, string name) =>
        (T)typeof(Enemy).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(enemy);
}
