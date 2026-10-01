using System;
using System.Collections;
using UnityEngine;

public abstract class HandWeapon : Holdable, IInteractable
{
    public bool CanInteract => true;

    [SerializeField]
    private HandWeaponDefinition definition;

    [SerializeField] protected Transform muzzle;

    protected int currentAmmoInMagazine;
    protected int currentAmmoReserve;

    protected bool triggerHeld;
    protected float nextShotTime;

    protected bool isReloading;
    private Coroutine reloadCoroutine;

    private readonly ProjectileShooter shooter = new();

    public event Action<HandWeapon> OnWeaponUpdated;

    public event Action<float> OnReloadProgress;

    protected bool FireProjectile(Vector3 position, Vector3 direction) =>
        shooter.Fire(definition.projectileDefinition, definition.fireStats, definition.hitTypes,
            definition.hitEffects, position, direction, definition.targetLayers, transform.root);

    protected virtual void OnDestroy() => shooter.Dispose();

    protected float ShotInterval => 60f / definition.fireStats.shotsPerMinute;

    private Camera playerCamera;

    private float aimDistance = 1000f;

    [SerializeField]
    private LayerMask aimLayers;

    protected override void Awake()
    {
        base.Awake();
        currentAmmoInMagazine = definition.magazineSize;
        currentAmmoReserve = definition.startingAmmo;
        playerCamera = Camera.main;
    }

    public override void BindEvents()
    {
        InputManager.Instance.Actions.Player.Reload.performed += HandleReloadRequest;
    }

    public override void UnbindEvents()
    {
        InputManager.Instance.Actions.Player.Reload.performed -= HandleReloadRequest;
    }

    private void HandleReloadRequest(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        TryReload();
    }

    private void TryReload()
    {
        if (isReloading)
            return;

        if (currentAmmoInMagazine >= definition.magazineSize)
            return;

        if (currentAmmoReserve <= 0)
            return;

        Reload();
    }

    private void Reload()
    {
        reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        triggerHeld = false;

        float elapsedTime = 0f;
        float reloadTime = definition.reloadTime;

        while (elapsedTime < reloadTime)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / reloadTime);

            OnReloadProgress?.Invoke(progress);

            yield return null;
        }

        int missingAmmo = definition.magazineSize - currentAmmoInMagazine;
        int reloadedAmmo = Math.Min(missingAmmo, currentAmmoReserve);

        currentAmmoInMagazine += reloadedAmmo;
        currentAmmoReserve -= reloadedAmmo;

        isReloading = false;
        reloadCoroutine = null;

        OnReloadProgress?.Invoke(1f);
        OnWeaponUpdated?.Invoke(this);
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
        if (isReloading)
            return false;

        if (Time.time < nextShotTime)
            return false;

        if (currentAmmoInMagazine <= 0 || !definition.fireStats.CanFire)
            return false;

        if (!Shoot(player)) 
            return false;

        if(definition.shotSfx != null)
            AudioManager.Instance.Play(definition.shotSfx, muzzle.position);

        nextShotTime = Time.time + ShotInterval;

        currentAmmoInMagazine--;

        OnWeaponUpdated?.Invoke(this);

        if (currentAmmoInMagazine <= 0)
            TryReload();

        return true;
    }

    protected abstract bool Shoot(Player player);

    private void StartBurst(Player player)
    {
        throw new NotImplementedException();
    }

    public override void EquipItem()
    {
        base.EquipItem();
        HandWeaponManager.Instance.SetCurrentHandWeapon(this);
        if (currentAmmoInMagazine <= 0)
            TryReload();
    }

    public override void UnequipItem()
    {
        CancelReload();
        base.UnequipItem();
        HandWeaponManager.Instance.SetCurrentHandWeapon(null);
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        CancelReload();
        base.DropItem(player, dropOrigin);
        HandWeaponManager.Instance.SetCurrentHandWeapon(null);
    }

    public int GetAmmoInMagazine()
    {
        return currentAmmoInMagazine;
    }

    public int GetAmmoInReserve()
    {
        return currentAmmoReserve;
    }

    private void CancelReload()
    {
        if (!isReloading)
            return;

        if (reloadCoroutine != null)
        {
            StopCoroutine(reloadCoroutine);
            OnReloadProgress?.Invoke(0f);
            reloadCoroutine = null;
        }

        isReloading = false;
    }

    public override Sprite GetItemSprite()
    {
        return definition.icon;
    }

    public HandWeaponDefinition GetHandWeaponDefinition()
    {
        return definition;
    }

    public void AddMagazine()
    {
        currentAmmoReserve += definition.magazineSize;
        OnWeaponUpdated?.Invoke(this);
    }

    private Vector3 GetAimPoint()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, aimLayers))
            return hit.point;

        return playerCamera.transform.position + playerCamera.transform.forward * aimDistance;
    }

    protected Vector3 GetShootDirection(Transform muzzle)
    {
        Vector3 aimPoint = GetAimPoint();

        return (aimPoint - muzzle.position).normalized;
    }
}

public enum FireMode
{
    SemiAutomatic,
    Automatic,
    Burst
}
