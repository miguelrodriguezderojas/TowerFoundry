using System;
using UnityEngine;

public abstract class HandWeapon : Holdable, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private HandWeaponDefinition definition;

    [SerializeField] protected Transform muzzle;

    protected int currentAmmo;

    protected bool triggerHeld;
    protected float nextShotTime;

    private readonly ProjectileShooter shooter = new();

    protected bool FireProjectile(Vector3 position, Vector3 direction) =>
        shooter.Fire(definition.projectileDefinition, definition.fireStats, definition.hitTypes,
            definition.hitEffects, position, direction, definition.targetLayers, transform.root);

    protected virtual void OnDestroy() => shooter.Dispose();

    protected float ShotInterval => 60f / definition.fireStats.shotsPerMinute;

    protected override void Awake()
    {
        base.Awake();
        currentAmmo = definition.magazineSize;
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;

        PickUpItem(player);
    }

    public override void UseItem(Player player)
    {
        triggerHeld = true;

        switch (definition.fireMode)
        {
            case FireMode.SemiAutomatic:
                TryShoot(player);
                break;

            case FireMode.Burst:
                StartBurst(player);
                break;
        }
    }

    public override void CancelUseItem(Player player)
    {
        triggerHeld = false;
    }

    protected virtual void Update()
    {
        if (!isHeld)
            return;

        if (definition.fireMode == FireMode.Automatic && triggerHeld)
        {
            TryShoot(null);
        }
    }

    protected bool TryShoot(Player player)
    {
        if (Time.time < nextShotTime)
            return false;

        if (currentAmmo <= 0 || !definition.fireStats.CanFire)
            return false;

        if (!Shoot(player)) return false;

        nextShotTime = Time.time + ShotInterval;

        currentAmmo--;


        return true;
    }

    protected abstract bool Shoot(Player player);

    private void StartBurst(Player player)
    {
        throw new NotImplementedException();
    }
}

public enum FireMode
{
    SemiAutomatic,
    Automatic,
    Burst
}