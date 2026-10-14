[System.Serializable]
public class SizeScaling
{
    public float multiplier = 1f;
    public float baseValue = 0f;

    public float Evaluate(float size)
    {
        return baseValue + size * multiplier;
    }
}