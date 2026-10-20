using UnityEngine;

public interface IPoolablePrefab
{
    public void InitializePool(PrefabPool prefabPool);

    public void OnRent();

    public void OnReturn();
}
