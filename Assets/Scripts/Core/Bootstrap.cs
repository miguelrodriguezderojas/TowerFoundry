using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField]
    private List<MonoBehaviour> gameSystems = new();

    private readonly List<IGameSystem> systems = new();

    [SerializeField]
    private List<MonoBehaviour> worldSystems = new();

    private readonly List<IWorldInitializable> worldInitializables = new();

    private async void Start()
    {
        foreach (var behaviour in gameSystems)
        {
            if (behaviour is IGameSystem system)
                systems.Add(system);
        }

        foreach(var worldSystem in worldSystems)
        {
            if (worldSystem is IWorldInitializable system)
                worldInitializables.Add(system);
        }

        await InitializeSystems();
    }

    private async Task InitializeSystems()
    {
        foreach (var system in systems)
            await system.Initialize();

        foreach (var system in systems)
            await system.InitializeWorld();

        foreach (var system in worldInitializables)
            await system.InitializeWorld();

        foreach (var system in systems)
            await system.StartGame();

        
    }
}