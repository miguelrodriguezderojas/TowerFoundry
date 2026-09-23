using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Tower Foundry/Hordes/Actions/Wait", fileName = "WaitAction_")]
public class WaitAction : HordeAction
{
    [SerializeField]
    private float duration = 1f;

    public override IEnumerator Execute(HordeManager manager)
    {
        yield return new WaitForSeconds(duration);
    }

    public override List<SpawnDirection> GetActionDirections()
    {
        return new List<SpawnDirection>();
    }

    public override List<SpawnAction> GetSpawnActions()
    {
        return null;
    }
}