using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Waves/Actions/Spawn")]
public class SpawnWaveAction : WaveAction
{
    public EnemyDefinition enemy;

    public int amount = 10;

    public float interval = 0.5f;

    public override IEnumerator Execute(WaveRunner runner)
    {
        yield return runner.SpawnEnemies(this);
    }
}