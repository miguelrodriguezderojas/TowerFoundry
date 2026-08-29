using System.Collections;
using System.Collections.Generic;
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
}