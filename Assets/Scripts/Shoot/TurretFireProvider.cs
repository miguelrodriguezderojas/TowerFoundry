using System;
using System.Diagnostics.Contracts;
using UnityEngine;

public class TurretFireProvider
{
    public float ShotsPerMinute;

    public TurretFireType FireType;

    public TurretFireMode FireMode;

    private float nextShootTimer;

    private float shootInterval => 60f / ShotsPerMinute;

    public event Action OnShot;

    public void Tick()
    {
        if (Time.time >= nextShootTimer)
        {
            nextShootTimer = Time.time + shootInterval;

            OnShot?.Invoke();
        }
    }
}