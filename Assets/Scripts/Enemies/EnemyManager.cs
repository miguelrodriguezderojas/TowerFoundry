using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    private readonly List<Enemy> aliveEnemies = new();

    public int AliveCount => aliveEnemies.Count;

    private void Awake()
    {
        Instance = this;
    }

    public void Register(Enemy enemy)
    {
        if (!aliveEnemies.Contains(enemy))
            aliveEnemies.Add(enemy);
    }

    public void Unregister(Enemy enemy)
    {
        if(aliveEnemies.Contains(enemy))
            aliveEnemies.Remove(enemy);
    }

    public List<Enemy> GetEnemies()
    {
        return aliveEnemies;
    }
}