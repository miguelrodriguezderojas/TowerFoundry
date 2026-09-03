using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class EnemyManager : MonoBehaviour, IGameSystem
{
    public static EnemyManager Instance;

    private readonly List<Enemy> aliveEnemies = new();

    public int AliveCount => aliveEnemies.Count;

    public int NorthCount => GetAliveCount(SpawnDirection.North);
    public int SouthCount => GetAliveCount(SpawnDirection.South);
    public int EastCount => GetAliveCount(SpawnDirection.East);
    public int WestCount => GetAliveCount(SpawnDirection.West);

    public event Action<Enemy> OnEnemyRegistered;

    public event Action<Enemy> OnEnemyUnregistered;

    private void Awake()
    {
        Instance = this;
    }

    public void Register(Enemy enemy)
    {
        if (aliveEnemies.Contains(enemy))
            return;

        aliveEnemies.Add(enemy);
        OnEnemyRegistered?.Invoke(enemy);
    }

    public void Unregister(Enemy enemy)
    {
        if (!aliveEnemies.Contains(enemy))
            return;
        
        aliveEnemies.Remove(enemy);
        OnEnemyUnregistered?.Invoke(enemy);
    }

    public List<Enemy> GetEnemies()
    {
        return aliveEnemies;
    }

    private int GetAliveCount(SpawnDirection direction)
    {
        int count = 0;

        foreach (Enemy enemy in aliveEnemies)
        {
            if (enemy.spawnDirection == direction)
                count++;
        }

        return count;
    }

    public Task Initialize()
    {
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
}