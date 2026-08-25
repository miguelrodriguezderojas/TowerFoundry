using UnityEngine;
using System.Collections;

public abstract class HordeAction : ScriptableObject
{
    public abstract IEnumerator Execute(HordeManager manager);
}