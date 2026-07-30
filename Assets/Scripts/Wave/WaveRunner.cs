using System;
using System.Collections;
using UnityEngine;

public class WaveRunner : MonoBehaviour
{
    [SerializeField]
    private WaveSpawner waveSpawner;

    public bool waveRunning = false;

    public void Run(WaveDefinition wave)
    {
        waveRunning = true;

        StartCoroutine(RunCoroutine(wave));      
    }

    private IEnumerator RunCoroutine(WaveDefinition wave)
    {
        foreach (WaveAction action in wave.actions)
        {
            yield return action.Execute(this);
        }

        waveRunning = false;
    }

    public IEnumerator SpawnEnemies(SpawnWaveAction action)
    {
        for (int i = 0; i < action.amount; i++)
        {
            waveSpawner.SpawnEnemy(action.enemy);

            // Esperar entre enemigos, excepto después del último
            if (i < action.amount - 1)
                yield return Wait(action.interval);
        }
    }

    public IEnumerator Wait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
    }
}
