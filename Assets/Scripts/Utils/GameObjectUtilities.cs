using UnityEngine;

public static class GameObjectUtilities
{
    public static void DestroyAllChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            Object.Destroy(child.gameObject);
        }
    }
}
