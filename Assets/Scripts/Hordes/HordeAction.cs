using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public abstract class HordeAction : ScriptableObject
{
    public abstract IEnumerator Execute(HordeManager manager);

    public abstract List<SpawnDirection> GetActionDirections();

    public abstract List<SpawnAction> GetSpawnActions();
}