using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class WaveManager : MonoBehaviour, IGameSystem
{
    [SerializeField]
    private List<WaveDefinition> waves;

    [SerializeField]
    private WaveRunner runner;

    public int CurrentWave { get; private set; } = -1;

    public void StartNextWave(InputAction.CallbackContext ctx)
    {
        if (!CurrentWaveIsDone())
            return;

        CurrentWave++;

        runner.Run(waves[CurrentWave]);
    }

    public Task Initialize()
    {
        InputManager.Instance.Actions.Player.StartWave.performed += StartNextWave;

        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        return Task.CompletedTask;
    }

    private bool CurrentWaveIsDone()
    {
        if (runner.waveRunning)
            return false;

        if (EnemyManager.Instance.AliveCount > 0)
            return false;

        return true;
    }
}