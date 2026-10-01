using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "SoundDefinition", menuName = "Audio/Sound Definition")]
public sealed class SoundDefinition : ScriptableObject
{
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.01f, 3f)] public float pitch = 1f;
    [Range(0f, 3f)] public float randomPitch;
    public bool spatial = true;
    [Min(0f)] public float minDistance = 1f;
    [Min(0f)] public float maxDistance = 50f;
    public AudioMixerGroup mixerGroup;
    public bool loop;

    internal AudioClip ChooseClip()
    {
        if (clips == null) return null;
        // Reservoir sampling selects uniformly among usable clips without allocations.
        AudioClip selected = null;
        int validCount = 0;
        foreach (AudioClip clip in clips)
            if (clip != null && Random.Range(0, ++validCount) == 0) selected = clip;
        return selected;
    }

    internal static float FiniteOr(float value, float fallback)
    {
        return float.IsNaN(value) || float.IsInfinity(value) ? fallback : value;
    }
}
