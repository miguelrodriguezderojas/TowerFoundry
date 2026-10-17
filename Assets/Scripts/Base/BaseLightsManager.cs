using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class BaseLightsManager : MonoBehaviour, IWorldInitializable
{
    [SerializeField]
    private List<BaseLight> baseLights;

    [SerializeField]
    private Color defaultColor;

    [SerializeField]
    private Color alarmColor;

    private List<LightsState> lightsStates = new List<LightsState>();

    public Task InitializeWorld()
    {
        EnemyManager.Instance.OnEnemyRegistered += HandleEnemyRegistered;
        EnemyManager.Instance.OnEnemyUnregistered += HandleEnemyUnregistered;

        InitializeLights();

        return Task.CompletedTask;
    }

    private void InitializeLights()
    {
        List<BaseLight> northLights = baseLights.Where(x => x.spawnDirections.Contains(SpawnDirection.North)).ToList();
        List<BaseLight> eastLights = baseLights.Where(x => x.spawnDirections.Contains(SpawnDirection.East)).ToList();
        List<BaseLight> westLights = baseLights.Where(x => x.spawnDirections.Contains(SpawnDirection.West)).ToList();
        List<BaseLight> southLights = baseLights.Where(x => x.spawnDirections.Contains(SpawnDirection.South)).ToList();

        lightsStates.Add(CreateLightState(northLights, SpawnDirection.North));
        lightsStates.Add(CreateLightState(eastLights, SpawnDirection.East));
        lightsStates.Add(CreateLightState(westLights, SpawnDirection.West));
        lightsStates.Add(CreateLightState(southLights, SpawnDirection.South));
    }

    private LightsState CreateLightState(List<BaseLight> lights, SpawnDirection direction)
    {
        LightsState lightsState = new LightsState
        {
            BaseLights = lights,
            SpawnDirection = direction,
            Active = false
        };

        return lightsState;
    }

    private void HandleEnemyRegistered(Enemy enemy)
    {
        SpawnDirection direction = enemy.SpawnDirection;

        LightsState lightsState = lightsStates.FirstOrDefault(x => x.SpawnDirection == direction);

        if (lightsState.Active)
            return;

        lightsState.Active = true;

        SetAlarmLights(lightsState);
    }

    private void HandleEnemyUnregistered(Enemy enemy)
    {
        SpawnDirection direction = enemy.SpawnDirection;

        LightsState lightsState = lightsStates.FirstOrDefault(x => x.SpawnDirection == direction);

        int remainingEnemies = 0;

        switch (direction)
        {
            case SpawnDirection.North:
                remainingEnemies = EnemyManager.Instance.NorthCount;
                break;

            case SpawnDirection.East:
                remainingEnemies = EnemyManager.Instance.EastCount;
                break;

            case SpawnDirection.West:
                remainingEnemies = EnemyManager.Instance.WestCount;
                break;

            case SpawnDirection.South:
                remainingEnemies = EnemyManager.Instance.SouthCount;
                break;

        }

        if (remainingEnemies > 0)
            return;

        lightsState.Active = false;

        SetDefaultLights(lightsState);
    }

    private void SetAlarmLights(LightsState lightsState)
    {
        foreach(BaseLight baseLight in lightsState.BaseLights)
        {
            if (baseLight.spawnDirections.Count <= 0)
                return;

            baseLight.SetLightColor(alarmColor);
        }
    }

    private void SetDefaultLights(LightsState lightsState)
    {
        foreach (BaseLight baseLight in lightsState.BaseLights)
        {
            if (baseLight.spawnDirections.Count <= 0)
                return;

            bool globalStatus = false;

            foreach (SpawnDirection direction in baseLight.spawnDirections)
            {
                LightsState lights = lightsStates.FirstOrDefault(x => x.SpawnDirection == direction);

                if (lights.Active)
                {
                    globalStatus = true;
                }

            }

            if (!globalStatus)
                baseLight.SetLightColor(defaultColor);
        }
    }
}

class LightsState
{
    public List<BaseLight> BaseLights;

    public SpawnDirection SpawnDirection;

    public bool Active;
}