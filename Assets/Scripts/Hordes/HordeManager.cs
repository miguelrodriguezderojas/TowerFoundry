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

    private Coroutine currentHordeCoroutine;

    [SerializeField]
    private Transform EnemiesParent;

    public event Action<HordeDefinition, int> OnNewHorde;

    private int currentHordeKills = 0;

    public event Action OnHordeEnd;

    public event Action OnHordeStart;

    private void Awake()
    {
        Instance = this;
    }

    public bool TryStartHorde()
    {
        if (currentHordeIndex >= hordes.Count)
            return false;

        StartHorde(hordes[currentHordeIndex]);
        
        return true;
    }

    public void TryStartHordeInput(InputAction.CallbackContext ctx)
    {
        TryStartHorde();
    }

    public void StartHorde(HordeDefinition horde)
    {
        if (currentHordeCoroutine != null)
            StopCoroutine(currentHordeCoroutine);

        currentHordeCoroutine = StartCoroutine(ExecuteHorde(horde));

        OnHordeStart?.Invoke();
    }

    private IEnumerator ExecuteHorde(HordeDefinition horde)
    {
        foreach (HordeAction action in horde.Actions)
        {
            if (action == null)
                continue;

            yield return action.Execute(this);
        }

        currentHordeCoroutine = null;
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
        InputManager.Instance.Actions.Player.StartWave.performed += TryStartHordeInput;
        EnemyManager.Instance.OnEnemyUnregistered += HandleEnemyKill;

        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        OnNewHorde?.Invoke(hordes[currentHordeIndex], currentHordeIndex);

        return Task.CompletedTask;
    }

    private void HandleEnemyKill(Enemy enemy)
    {
        currentHordeKills++;

        if(currentHordeKills >= hordes[currentHordeIndex].GetHordeEnemiesCount())
        {
            EndHorde();
        }
    }

    private void EndHorde()
    {
        currentHordeKills = 0;

        OnHordeEnd?.Invoke();

        currentHordeIndex++;

        OnNewHorde?.Invoke(hordes[currentHordeIndex], currentHordeIndex);
    }
}