using UnityEngine;

[System.Serializable]
public class PowerScaling
{
    public float multiplier = 1f;
    public float minValue = 0f;
    public float maxValue = Mathf.Infinity;

    public float Evaluate(float power)
    {
        return Mathf.Clamp(
            power * multiplier,
            minValue,
            maxValue
        );
    }
}