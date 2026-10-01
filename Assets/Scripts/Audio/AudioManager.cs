using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField, Min(1)] private int initialPoolCapacity = 24;
    [SerializeField] private Transform poolRoot;
    private AudioSourcePool pool;
    private ulong nextPlaybackId;
    private readonly List<Playback> active = new List<Playback>(24);

    public int PoolCapacity => pool == null ? 0 : pool.Capacity;
    public int ActiveSoundCount => active.Count;

    private struct Playback
    {
        internal ulong id;
        internal AudioSource source;
        internal Transform target;
        internal bool followsTarget;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        if (poolRoot == null || poolRoot.parent != transform)
        {
            poolRoot = new GameObject("AudioPool").transform;
            poolRoot.SetParent(transform, false);
        }
        pool = new AudioSourcePool(poolRoot, Mathf.Max(1, initialPoolCapacity));
    }

    /// <summary>Uses the definition's spatial and loop settings; returns a stoppable token.</summary>
    public AudioHandle Play(SoundDefinition sound) => StartSound(sound, Vector3.zero, null, false, false);
    public AudioHandle Play(SoundDefinition sound, Vector3 position) => StartSound(sound, position, null, false, false);
    public AudioHandle Play(SoundDefinition sound, Transform target) => StartSound(sound, target != null ? target.position : Vector3.zero, target, true, false);
    public AudioHandle PlayLoop(SoundDefinition sound) => StartSound(sound, Vector3.zero, null, false, true);
    public AudioHandle PlayLoop(SoundDefinition sound, Vector3 position) => StartSound(sound, position, null, false, true);
    public AudioHandle PlayLoop(SoundDefinition sound, Transform target) => StartSound(sound, target != null ? target.position : Vector3.zero, target, true, true);

    private AudioHandle StartSound(SoundDefinition sound, Vector3 position, Transform target, bool followsTarget, bool forceLoop)
    {
        if (sound == null || pool == null || !isActiveAndEnabled || (followsTarget && target == null)) return default;
        AudioClip clip = sound.ChooseClip();
        if (clip == null) return default;
        AudioSource source = pool.Rent();
        source.transform.position = position;
        source.clip = clip;
        source.volume = Mathf.Clamp01(SoundDefinition.FiniteOr(sound.volume, 1f));
        float offset = Mathf.Clamp(SoundDefinition.FiniteOr(sound.randomPitch, 0f), 0f, 3f);
        source.pitch = Mathf.Clamp(SoundDefinition.FiniteOr(sound.pitch, 1f) + Random.Range(-offset, offset), 0.01f, 3f);
        source.outputAudioMixerGroup = sound.mixerGroup;
        source.spatialBlend = sound.spatial ? 1f : 0f;
        source.minDistance = Mathf.Max(0f, SoundDefinition.FiniteOr(sound.minDistance, 1f));
        source.maxDistance = Mathf.Max(source.minDistance, SoundDefinition.FiniteOr(sound.maxDistance, 50f));
        source.loop = forceLoop || sound.loop;
        // Zero is reserved for an invalid/default handle.
        if (++nextPlaybackId == 0) ++nextPlaybackId;
        active.Add(new Playback { id = nextPlaybackId, source = source, target = target, followsTarget = followsTarget });
        source.Play();
        return new AudioHandle(this, nextPlaybackId);
    }

    private void LateUpdate()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Playback playback = active[i];
            if (playback.source == null || (playback.followsTarget && playback.target == null))
            {
                ReleaseAt(i);
                continue;
            }
            if (playback.followsTarget) playback.source.transform.position = playback.target.position;
            // Listener pause makes isPlaying false, but the sound must remain rented.
            if (!playback.source.loop && !AudioListener.pause && !playback.source.isPlaying) ReleaseAt(i);
        }
    }

    internal bool IsPlaying(ulong id)
    {
        foreach (Playback playback in active)
            if (playback.id == id) return playback.source != null && (!playback.followsTarget || playback.target != null);
        return false;
    }

    internal void Stop(ulong id)
    {
        for (int i = 0; i < active.Count; i++)
            if (active[i].id == id) { ReleaseAt(i); return; }
    }

    private void ReleaseAt(int index)
    {
        pool.Release(active[index].source);
        int last = active.Count - 1;
        active[index] = active[last];
        active.RemoveAt(last);
    }

    private void OnDisable()
    {
        for (int i = active.Count - 1; i >= 0; i--) ReleaseAt(i);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
