using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hordes/Horde Definition", fileName = "Horde_")]
public class HordeDefinition : ScriptableObject
{
    [SerializeField]
    private HordeAction[] actions;

    public HordeAction[] Actions => actions;

    [HideInInspector]
    public List<EntryData> entryDatas = new List<EntryData>();

    public List<EntryData> GetEntryDatas()
    {
        Initialize();

        LoadEnemies();

        return entryDatas;
    }

    public void Initialize()
    {
        entryDatas.Clear();
        foreach (SpawnDirection direction in Enum.GetValues(typeof(SpawnDirection)))
        {
            EntryData entryData = new EntryData();
            entryData.direction = direction;
            entryDatas.Add(entryData);
        }
    }

    private void LoadEnemies()
    {
        List<SpawnAction> hordeSpawnActions = new List<SpawnAction>();

        foreach(HordeAction action in actions)
        {
            List<SpawnAction> actionSpawnActions = action.GetSpawnActions();

            if(actionSpawnActions != null && actionSpawnActions.Count > 0)
            {
                hordeSpawnActions.AddRange(actionSpawnActions);
            }
        }

        foreach(SpawnAction spawnAction in hordeSpawnActions)
        {
            SpawnDirection direction = spawnAction.GetSpawnDirection();
            EnemyDefinition definition = spawnAction.GetEnemyDefinition();
            int amount = spawnAction.GetEnemiesAmount();

            RegisterEnemies(direction, definition, amount);
        }
    }

    private void RegisterEnemies(SpawnDirection spawnDirection, EnemyDefinition enemyDefinition, int amount)
    {
        EntryData entryData = entryDatas.FirstOrDefault(x => x.direction == spawnDirection);

        if (entryData == null)
            return;

        entryData.RegisterEnemies(enemyDefinition, amount);
    }

    public int GetHordeEnemiesCount()
    {
        int amount = 0;

        foreach(EntryData entryData in entryDatas)
        {
            amount += entryData.GetEnemiesAmount();
        }

        return amount;
    }

    public List<SpawnDirection> GetHordeDirections()
    {
        return actions
            .SelectMany(x => x.GetActionDirections())
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }
}

[Serializable]
public class EntryData
{
    public SpawnDirection direction;

    [SerializeField]
    public Dictionary<EnemyDefinition, int> EnemiesDictionary = new Dictionary<EnemyDefinition, int>();

    public void RegisterEnemies(EnemyDefinition enemyDefinition, int amount)
    {
        if (EnemiesDictionary.ContainsKey(enemyDefinition))
        {
            int previousAmount = 0;
            EnemiesDictionary.TryGetValue(enemyDefinition, out previousAmount);

            EnemiesDictionary[enemyDefinition] = previousAmount + amount;
        }
        else
        {
            EnemiesDictionary.Add(enemyDefinition, amount);
        }
    }

    public int GetEnemiesAmount()
    {
        int amount = 0;

        foreach (EnemyDefinition enemyDefinition in EnemiesDictionary.Keys)
        {
            amount += EnemiesDictionary[enemyDefinition];
        }

        return amount;
    }
}
