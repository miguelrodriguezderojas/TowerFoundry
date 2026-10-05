using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RoundRewardManager))]
public class HordeManager : MonoBehaviour, IGameSystem
{
    [Header("MAX ENEMIES")]
    [SerializeField]
    private int maxAliveEnemies = 0;

    public static HordeManager Instance;
    [Header("SPAWNS")]
    [SerializeField] private List<HordeSpawn> spawns = new();
    [SerializeField] private List<HordeDefinition> hordes = new();
    [SerializeField] private Transform EnemiesParent;
    private int currentHordeIndex;
    private Coroutine currentHordeCoroutine;
    private readonly HashSet<Enemy> waveEnemies = new();
    private readonly Dictionary<Enemy, EnemyPool> enemyPools = new();
    private bool spawningFinished;
    private bool initialized;
    private bool completing;
    private EnemyManager enemyManager;
    private InputManager inputManager;

    public RoundRewardManager Rewards { get; private set; }
    public int CurrentHordeIndex => currentHordeIndex;
    public HordeDefinition CurrentHorde => currentHordeIndex < hordes.Count ? hordes[currentHordeIndex] : null;
    public bool IsWaveActive { get; private set; }
    public bool IsAwaitingReward { get; private set; }
    public bool CanStartHorde => initialized && !completing && !IsWaveActive && !IsAwaitingReward && CurrentHorde != null &&
        Rewards != null && Rewards.WaveIndex == currentHordeIndex && Rewards.CurrentRewards.Count == 3;
    public int RemainingWaveEnemies => waveEnemies.Count;
    public event Action<HordeDefinition, int> OnNewHorde;
    public event Action OnHordeEnd;
    public event Action OnHordeStart;
    public event Action OnCampaignCompleted;

    private void Awake()
    {
        Instance = this;
        Rewards = GetComponent<RoundRewardManager>();
        if (Rewards == null) Rewards = gameObject.AddComponent<RoundRewardManager>();
    }

    public bool TryStartHorde()
    {
        if (!CanStartHorde) return false;
        StartHorde(CurrentHorde);
        return true;
    }
    public void TryStartHordeInput(InputAction.CallbackContext ctx) => TryStartHorde();

    // The public entry point cannot bypass the reward gate or restart an active wave.
    public void StartHorde(HordeDefinition horde)
    {
        if (!CanStartHorde || horde != CurrentHorde) return;
        IsWaveActive = true;
        spawningFinished = false;
        waveEnemies.Clear();

        NotificationManager.Instance.Show(GetStartingHordeNotification(horde));

        OnHordeStart?.Invoke();
        currentHordeCoroutine = StartCoroutine(ExecuteHorde(horde));
    }

    private NotificationData GetStartingHordeNotification(HordeDefinition hordeDefinition)
    {
        List<SpawnDirection> directions = hordeDefinition.GetHordeDirections();

        string directionsText = string.Join(", ", directions);

        NotificationData notification = new NotificationData()
        {
            Type = NotificationType.State,
            Header = $"Enemies incoming - {directionsText}",
            Content = "Enemies detected in the area, defend the base"
        };

        return notification;
    }

    private IEnumerator ExecuteHorde(HordeDefinition horde)
    {
        // Ensure the coroutine handle is assigned even for empty waves.
        yield return null;
        if (horde.Actions != null)
            foreach (var action in horde.Actions)
                if (action != null)
                    yield return action.Execute(this);
        currentHordeCoroutine = null;
        spawningFinished = true;
        TryCompleteWave();
    }

    public void Spawn(EnemyDefinition definition, SpawnDirection direction)
    {
        if (!IsWaveActive) 
            return;
        var spawn = spawns.FirstOrDefault(x => x != null && x.direction == direction);

        if (spawn == null || definition == null || definition.prefab == null)
        {
            Debug.LogWarning("Skipped an invalid wave spawn.", this);
            return;
        }
        if (!enemyPools.TryGetValue(definition.prefab, out var pool) || pool == null)
        {
            pool = EnemyPool.Create(definition.prefab, EnemiesParent != null ? EnemiesParent : transform);
            enemyPools[definition.prefab] = pool;
        }

        var enemy = pool.GetEnemy(spawn.GetSpawnPoint(), Quaternion.identity);

        waveEnemies.Add(enemy);
        
        enemy.Initialize(definition, direction);
    }

    public Task Initialize()
    {
        if (initialized) return Task.CompletedTask;
        inputManager = InputManager.Instance;
        enemyManager = EnemyManager.Instance;
        if (enemyManager != null) enemyManager.OnEnemyUnregistered += HandleEnemyKill;
        Rewards.OnRewardClaimed += AdvanceAfterReward;
        initialized = true;
        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        NotificationManager.Instance.Show(GetBetweenRoundsNotification());
        return Task.CompletedTask;
    }

    private NotificationData GetBetweenRoundsNotification()
    {
        NotificationData notification = new NotificationData()
        {
            Type = NotificationType.State,
            Header = "Prepare your defenses",
            Content = "Get ready and call the next wave when you´r ready"
        };

        return notification;
    }

    public Task StartGame()
    {
        PrepareCurrentHorde();
        return Task.CompletedTask;
    }
    private void PrepareCurrentHorde()
    {
        if (CurrentHorde == null) { OnCampaignCompleted?.Invoke(); return; }
        Rewards.PrepareWave(currentHordeIndex);

        NotificationManager.Instance.Show(GetBetweenRoundsNotification());

        OnNewHorde?.Invoke(CurrentHorde, currentHordeIndex);
    }
    private void HandleEnemyKill(Enemy enemy)
    {
        if (!IsWaveActive || !waveEnemies.Remove(enemy)) return;
        TryCompleteWave();
    }
    private void TryCompleteWave()
    {
        // A gap between spawn batches is not the end of a wave.
        if (!IsWaveActive || !spawningFinished || waveEnemies.Count != 0) return;
        IsWaveActive = false;
        IsAwaitingReward = true;
        completing = true;

        NotificationManager.Instance.Show(GetClaimRewardNotification());

        try
        {
            Rewards.CompleteWave(currentHordeIndex);
            OnHordeEnd?.Invoke();
        }
        finally { completing = false; }
        if (!Rewards.HasPendingReward) AdvanceAfterReward(null);
    }
    private void AdvanceAfterReward(RoundReward _)
    {
        if (completing || !IsAwaitingReward || Rewards.HasPendingReward) return;
        IsAwaitingReward = false;
        currentHordeIndex++;
        PrepareCurrentHorde();
    }
    private void OnDestroy()
    {
        if (enemyManager != null) enemyManager.OnEnemyUnregistered -= HandleEnemyKill;
        if (Rewards != null) Rewards.OnRewardClaimed -= AdvanceAfterReward;
        if (Instance == this) Instance = null;
    }

    private NotificationData GetClaimRewardNotification()
    {
        NotificationData notification = new NotificationData()
        {
            Type = NotificationType.State,
            Header = "Horde completed",
            Content = "Claim your horde reward in the console"
        };

        return notification;
    }

    public IEnumerator WaitForEnemySlot()
    {
        while (IsWaveActive && maxAliveEnemies > 0 && enemyManager.AliveCount >= maxAliveEnemies)
            yield return null;
    }
}
