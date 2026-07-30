using UnityEngine;

public abstract class WaveAction : ScriptableObject
{
    public abstract System.Collections.IEnumerator Execute(WaveRunner runner);
}