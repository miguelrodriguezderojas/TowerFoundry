/// <summary>A playback token. Copies remain safe after its pooled source is reused.</summary>
public readonly struct AudioHandle
{
    private readonly AudioManager manager;
    private readonly ulong playbackId;

    internal AudioHandle(AudioManager manager, ulong playbackId)
    {
        this.manager = manager;
        this.playbackId = playbackId;
    }

    public bool IsPlaying => manager != null && manager.IsPlaying(playbackId);

    public void Stop()
    {
        if (manager != null) manager.Stop(playbackId);
    }
}
