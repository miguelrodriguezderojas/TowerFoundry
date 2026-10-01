using System.Collections.Generic;
using UnityEngine;

/// <summary>Owns reusable sources under a dedicated manager child.</summary>
internal sealed class AudioSourcePool
{
    private readonly Transform root;
    private readonly Stack<AudioSource> available = new Stack<AudioSource>();
    public int Capacity { get; private set; }

    internal AudioSourcePool(Transform root, int initialCapacity)
    {
        this.root = root;
        for (int i = 0; i < initialCapacity; i++) available.Push(Create());
    }

    internal AudioSource Rent()
    {
        AudioSource source = null;
        while (available.Count > 0 && source == null) source = available.Pop();
        if (source == null) source = Create();
        Reset(source);
        source.gameObject.SetActive(true);
        return source;
    }

    internal void Release(AudioSource source)
    {
        if (source == null) return;
        Reset(source);
        source.gameObject.SetActive(false);
        available.Push(source);
    }

    private AudioSource Create()
    {
        var source = new GameObject("AudioSource").AddComponent<AudioSource>();
        Capacity++;
        Reset(source);
        source.gameObject.SetActive(false);
        return source;
    }

    private void Reset(AudioSource source)
    {
        source.Stop();
        source.clip = null;
        source.playOnAwake = false;
        source.loop = false;
        source.outputAudioMixerGroup = null;
        source.volume = 1f;
        source.pitch = 1f;
        source.spatialBlend = 0f;
        source.minDistance = 1f;
        source.maxDistance = 50f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.spread = 0f;
        source.panStereo = 0f;
        source.priority = 128;
        source.mute = false;
        source.bypassEffects = false;
        source.bypassListenerEffects = false;
        source.bypassReverbZones = false;
        source.ignoreListenerPause = false;
        source.ignoreListenerVolume = false;
        source.reverbZoneMix = 1f;
        source.enabled = true;
        source.transform.SetParent(root, false);
        source.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        source.transform.localScale = Vector3.one;
    }
}
