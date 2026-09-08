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

    protected ProjectilePool projectilePool;

    protected float ShotInterval => 60f / definition.shotsPerMinute;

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

        if (currentAmmo <= 0)
            return false;

        nextShotTime = Time.time + ShotInterval;

        currentAmmo--;

        Shoot(player);

        return true;
    }

    protected abstract void Shoot(Player player);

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