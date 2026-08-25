using UnityEngine;
using System.Collections;

[CreateAssetMenu(
    menuName = "Tower Foundry/Hordes/Actions/Spawn",
    fileName = "SpawnAction_"
)]
public class SpawnAction : HordeAction
{
    [SerializeField]
    private EnemyDefinition enemyDefinition;

    [SerializeField]
    private int amount = 1;

    [SerializeField]
    private SpawnDirection direction;

    public override IEnumerator Execute(HordeManager manager)
    {
        for (int i = 0; i < amount; i++)
        {
            manager.Spawn(enemyDefinition, direction);

            yield return null;
        }
    }
}