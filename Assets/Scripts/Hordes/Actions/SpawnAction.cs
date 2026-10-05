using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(
    menuName = "Tower Foundry/Hordes/Actions/Spawn",
    fileName = "SpawnAction_"
)]
public class SpawnAction : HordeAction
{
    [SerializeField]
    private EnemyDefinition enemyDefinition;

    [SerializeField]
    private int amountPerInterval = 1;

    [SerializeField]
    private float interval = 1f;

    [SerializeField]
    private int iterations = 1;

    [SerializeField]
    private SpawnDirection direction;

    public override IEnumerator Execute(HordeManager manager)
    {
        for (int iteration = 0; iteration < iterations; iteration++)
        {
            for (int i = 0; i < amountPerInterval; i++)
            {
                yield return manager.WaitForEnemySlot();

                manager.Spawn(enemyDefinition, direction);

                yield return null;
            }

            if (iteration < iterations - 1)
                yield return new WaitForSeconds(interval);
        }
    }

    public EnemyDefinition GetEnemyDefinition()
    {
        return enemyDefinition;
    }

    public int GetEnemiesAmount()
    {
        return amountPerInterval * iterations;
    }

    public SpawnDirection GetSpawnDirection()
    {
        return direction;
    }

    public override List<SpawnDirection> GetActionDirections()
    {
        List<SpawnDirection> directions = new List<SpawnDirection>();

        directions.Add(direction);

        return directions;
    }

    public override List<SpawnAction> GetSpawnActions()
    {
        List<SpawnAction> action = new List<SpawnAction>();
        action.Add(this);
        return action;
    }
}
