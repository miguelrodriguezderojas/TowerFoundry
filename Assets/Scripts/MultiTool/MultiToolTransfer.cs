using UnityEngine;

public class MultiToolTransfer
{
    private ScrewStorage toolStorage;

    private int amountPerTick = 5;

    private float interval = 0.1f;

    private IScrewStorage target;

    private bool active;

    private float nextTransfer;

    private bool eventsBound;

    public MultiToolTransfer(ScrewStorage toolStorage, int amountPerTick, float interval)
    {
        this.toolStorage = toolStorage;
        this.amountPerTick = amountPerTick;
        this.interval = interval;
    }

    public void BindEvents()
    {
        if (eventsBound || StorageFinder.Instance == null)
            return;

        StorageFinder.Instance.OnCurrentStoragerChanged += HandleStorage;
        eventsBound = true;
    }

    public void UnbindEvents()
    {
        if (!eventsBound)
            return;

        if (StorageFinder.Instance != null)
            StorageFinder.Instance.OnCurrentStoragerChanged -= HandleStorage;

        eventsBound = false;
        target = null;
    }

    public void Tick()
    {
        if (!active)
            return;

        if (Time.time >= nextTransfer)
        {
            Transfer();

            nextTransfer = Time.time + interval;
        }
    }

    public void Begin()
    {
        active = true;
    }

    public void End()
    {
        active = false;
    }

    private void HandleStorage(IScrewStorage storage)
    {
        target = storage;
    }

    private void Transfer()
    {
        if (target == null)
            return;

        ScrewTransfer.Transfer(
            toolStorage,
            target,
            amountPerTick);
    }

    public bool IsActive()
    {
        return active;
    }
}
