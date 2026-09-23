using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(
    menuName = "Tower Foundry/Hordes/Actions/Compound",
    fileName = "CompoundAction_"
)]
public class CompoundAction : HordeAction
{
    [SerializeField]
    private List<HordeAction> actions = new();

    public override IEnumerator Execute(HordeManager manager)
    {
        List<Coroutine> runningActions = new();

        foreach (HordeAction action in actions)
        {
            if (action == null)
                continue;

            Coroutine coroutine = manager.StartCoroutine(
                action.Execute(manager)
            );

            runningActions.Add(coroutine);
        }

        foreach (Coroutine coroutine in runningActions)
        {
            yield return coroutine;
        }
    }

    public override List<SpawnDirection> GetActionDirections()
    {
        return actions
        .SelectMany(action => action.GetActionDirections())
        .Distinct()
        .ToList();
    }

    public override List<SpawnAction> GetSpawnActions()
    {
        return actions.OfType<SpawnAction>().ToList();
    }
}