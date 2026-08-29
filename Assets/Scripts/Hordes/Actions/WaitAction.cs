using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Tower Foundry/Hordes/Actions/Wait", fileName = "WaitAction_")]
public class WaitAction : HordeAction
{
    [SerializeField]
    private float duration = 1f;

    public override IEnumerator Execute(HordeManager manager)
    {
        Debug.Log("Starting Wait Action");
        yield return new WaitForSeconds(duration);
        Debug.Log("Ending Wait Action");
    }
}