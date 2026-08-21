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

    private void OnEnable()
    {
        collector.OnScrewCollected += HandleScrewCollected;
    }

    private void OnDisable()
    {
        collector.OnScrewCollected -= HandleScrewCollected;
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

        attractParticles.Stop(true);
    }

    public override void AlternativeUseItem(Player player)
    {
        if (attractor.IsActive())
            return;
        transfer.Begin();
    }

    public override void CancelAlternativeUseItem(Player player)
    {
        transfer.End();
    }

    private void HandleScrewCollected(Screw screw)
    {
        attractor.TryRemoveAttractedScrew(screw);

        storage.Add(1);

        Destroy(screw.gameObject);
    }
}