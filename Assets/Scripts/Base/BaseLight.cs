using System.Collections.Generic;
using UnityEngine;

public class BaseLight : MonoBehaviour
{
    public Light baseLight;

    public List<SpawnDirection> spawnDirections;

    public void SetLightColor(Color color)
    {
        baseLight.color = color;
    }
}
