using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Waves/Actions/Wait")]
public class WaitWaveAction : WaveAction
{
    public float seconds = 3;

    public override IEnumerator Execute(WaveRunner runner)
    {
        yield return runner.Wait(seconds);
    }
}