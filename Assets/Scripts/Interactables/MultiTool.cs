using UnityEngine;

public class MultiTool : Holdable, IInteractable, IPlayerCurrencyContainer
{
    public int CurrentAmount => storage != null ? storage.CurrentAmount : 0;
    public event System.Action OnCurrencyChanged;
    private MultiToolAttractor attractor;

    private MultiToolTransfer transfer;

    private MultiToolSuctionVFX suctionVFX;

    public bool CanInteract => true;

    [Header("Attractor")]

    [SerializeField] private Transform attractionPoint;

    [SerializeField] private float radius = 5;

    [SerializeField] private float angle = 35;

    [SerializeField] private float searchInterval = 0.1f;

    [SerializeField] private LayerMask gearLayer;

    [Header("Transfer")]

    [SerializeField]
    private ScrewStorage toolStorage;

    [SerializeField]
    private int amountPerTick = 5;

    [SerializeField]
    private float interval = 0.1f;

    [Header("Collector")]

    [SerializeField]
    private MultiToolCollector collector;

    [Header("Storage")]

    [SerializeField]
    private ScrewStorage storage;

    [SerializeField]
    private ParticleSystem attractParticles;

    [SerializeField]
    private ParticleSystem transferParticles;

    private bool transferActive;

    [SerializeField]
    private float aimDistance = 100f;

    [SerializeField]
    private LayerMask aimLayer;

    [SerializeField]
    private StorageUI storageUI;

    public override void BindEvents()
    {
        collector.OnScrewCollected += HandleGearCollected;
        transfer.BindEvents();
    }

    public override void UnbindEvents()
    {
        collector.OnScrewCollected -= HandleGearCollected;
        transfer.UnbindEvents();
    }

    protected override void Awake()
    {
        base.Awake();
        transfer = new MultiToolTransfer(toolStorage, amountPerTick, interval);
        attractor = new MultiToolAttractor(attractionPoint, radius, angle, searchInterval, gearLayer);
        storage.OnAmountChanged += HandleCurrencyChanged;
        if (attractParticles != null)
        {
            suctionVFX = attractParticles.GetComponent<MultiToolSuctionVFX>();
            if (suctionVFX != null)
                suctionVFX.Configure(attractionPoint, radius, angle);
        }
        EnableStorageUI(false);
    }

    private void Update()
    {
        transfer.Tick();
        attractor.Tick();

        if (transferActive)
        {
            UpdateTransferDirection();
        }
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);

        EnableStorageUI(true);
    }

    public override void UseItem(Player player)
    {
        if (transfer.IsActive())
            return;
        attractor.Begin();

        if (suctionVFX != null)
            suctionVFX.Begin();
        else if (attractParticles != null)
            attractParticles.Play();
    }

    public override void CancelUseItem(Player player)
    {
        attractor.End();

        if (suctionVFX != null)
            suctionVFX.End();
        else if (attractParticles != null)
            attractParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void OnDestroy()
    {
        if (storage != null)
            storage.OnAmountChanged -= HandleCurrencyChanged;
    }

    public void Add(int amount) => storage.Add(amount);

    public int Remove(int amount) => storage.Remove(amount);

    public bool CanAfford(int amount) => storage.CanAfford(amount);

    private void HandleCurrencyChanged() => OnCurrencyChanged?.Invoke();

    private void OnDisable()
    {
        // Unequipping can disable the object before the input cancellation arrives.
        if (attractor != null)
            CancelUseItem(null);
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        CancelUseItem(player);
        CancelAlternativeUseItem(player);
        base.DropItem(player, dropOrigin);
        EnableStorageUI(false);
    }

    public override void AlternativeUseItem(Player player)
    {
        if (attractor.IsActive())
            return;
        transfer.Begin();

        transferActive = true;

        transferParticles.Play();
    }

    public override void CancelAlternativeUseItem(Player player)
    {
        transfer.End();

        transferActive = false  ;

        transferParticles.Stop();
    }

    private void HandleGearCollected(Gear gear)
    {
        attractor.TryRemoveAttractedGear(gear);

        storage.Add(1);

        GearsPool.instance.ReturnGear(gear);
    }

    private void UpdateTransferDirection()
    {
        if (Camera.main == null)
            return;

        Camera camera = Camera.main;

        Vector3 rayOrigin = camera.transform.position;
        Vector3 rayDirection = camera.transform.forward;

        Vector3 targetPoint;

        if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, aimDistance, aimLayer))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = rayOrigin + rayDirection * aimDistance;
        }

        Vector3 direction = targetPoint - transferParticles.transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transferParticles.transform.forward = direction.normalized;
    }

    private void EnableStorageUI(bool enabled)
    {
        storageUI.gameObject.SetActive(enabled);
    }
}
