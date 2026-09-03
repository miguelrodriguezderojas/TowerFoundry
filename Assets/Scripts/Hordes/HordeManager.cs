using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
public class HordeManager : MonoBehaviour, IGameSystem
{
    public static HordeManager Instance;

    [Header("SPAWNS")]

    [SerializeField]
    private List<HordeSpawn> spawns = new List<HordeSpawn>();

    [SerializeField]
    private List<HordeDefinition> hordes = new List<HordeDefinition>();

    private int currentHordeIndex = 0;

    private Coroutine currentHorde;

    [SerializeField]
    private Transform EnemiesParent;

    public event Action<HordeDefinition> OnNewHorde;

    private void Awake()
    {
        Instance = this;
    }

    public void TryStartHorde(InputAction.CallbackContext ctx)
    {
        if (currentHordeIndex + 1 > hordes.Count)
            return;

        StartHorde(hordes[currentHordeIndex]);

        currentHordeIndex++;
    }

    public void StartHorde(HordeDefinition horde)
    {
        if (currentHorde != null)
            StopCoroutine(currentHorde);

        currentHorde = StartCoroutine(ExecuteHorde(horde));
    }

    private IEnumerator ExecuteHorde(HordeDefinition horde)
    {
        foreach (HordeAction action in horde.Actions)
        {
            if (action == null)
                continue;

            yield return action.Execute(this);
        }

        currentHorde = null;
    }

    public void Spawn(EnemyDefinition enemyDefinition, SpawnDirection direction)
    {
        HordeSpawn spawn = spawns.FirstOrDefault(x => x.direction == direction);

        Vector3 spawnPoint = spawn.GetSpawnPoint();

        if (!NavMesh.SamplePosition(spawnPoint, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            Debug.LogWarning($"No NavMesh found near {spawnPoint}");
            return;
        }

        Vector3 directionToTarget = spawn.attackTransform.position - hit.position;
        directionToTarget.y = 0f;

        Quaternion rotation = Quaternion.LookRotation(directionToTarget);

        Enemy enemy = Instantiate(enemyDefinition.prefab, hit.position, rotation, EnemiesParent);

        enemy.Initialize(enemyDefinition, spawn.attackTransform, direction);
    }

    public Task Initialize()
    {
        InputManager.Instance.Actions.Player.StartWave.performed += TryStartHorde;

        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        OnNewHorde?.Invoke(hordes[currentHordeIndex]);

        return Task.CompletedTask;
    }
}