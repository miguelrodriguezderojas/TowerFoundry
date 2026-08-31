using UnityEngine;

public class MultiTool : Holdable, IInteractable
{
    private MultiToolAttractor attractor;

    private MultiToolTransfer transfer;

    public bool CanInteract => true;

    [Header("Attractor")]

    [SerializeField] private Transform attractionPoint;

    [SerializeField] private float radius = 5;

    [SerializeField] private float angle = 35;

    [SerializeField] private float searchInterval = 0.1f;

    [SerializeField] private LayerMask screwLayer;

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

    private void OnEnable()
    {
        collector.OnScrewCollected += HandleGearCollected;
    }

    private void OnDisable()
    {
        collector.OnScrewCollected -= HandleGearCollected;
    }

    protected override void Awake()
    {
        base.Awake();
        transfer = new MultiToolTransfer(toolStorage, amountPerTick, interval);
        attractor = new MultiToolAttractor(attractionPoint, radius, angle, searchInterval, screwLayer);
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
        transfer.BindEvents();
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);
        transfer.UnbindEvents();
    }

    public override void UseItem(Player player)
    {
        if (transfer.IsActive())
            return;
        attractor.Begin();

        attractParticles.Play();
    }

    public override void CancelUseItem(Player player)
    {
        attractor.End();

        attractParticles.Stop();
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

        if (Physics.Raycast(
            rayOrigin,
            rayDirection,
            out RaycastHit hit,
            aimDistance,
            aimLayer))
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
}