using System;
using System.Threading.Tasks;
using UnityEngine;

public class HandWeaponManager : MonoBehaviour, IGameSystem
{
    public static HandWeaponManager Instance;

    private HandWeapon currentHandWeapon;

    public event Action<HandWeapon> OnWeaponUpdate;

    public event Action<float> OnReloadProgress;

    private void Awake()
    {
        Instance = this;
    }

    public Task Initialize()
    {
        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        return Task.CompletedTask;
    }

    public void SetCurrentHandWeapon(HandWeapon handWeapon)
    {
        if(currentHandWeapon != null)
        {
            currentHandWeapon.OnWeaponUpdated -= WeaponUpdateEvent;
            currentHandWeapon.OnReloadProgress -= ReloadProgressEvent;
        }

        currentHandWeapon = handWeapon;

        if (currentHandWeapon != null)
        {
            currentHandWeapon.OnWeaponUpdated += WeaponUpdateEvent;
            currentHandWeapon.OnReloadProgress += ReloadProgressEvent;
        }

        WeaponUpdateEvent(currentHandWeapon);
    }

    private void WeaponUpdateEvent(HandWeapon handWeapon)
    {
        OnWeaponUpdate?.Invoke(handWeapon);
    }

    private void ReloadProgressEvent(float progress)
    {
        OnReloadProgress?.Invoke(progress);
    }
}
