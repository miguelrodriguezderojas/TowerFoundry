using UnityEngine;

public class BurstFireBattery : FireBattery
{
    /// Tiempo durante el que dispara la ráfaga.
    public float burstDuration = 1.5f;

    /// Multiplica la velocidad de disparo del arma.
    /// 2 = el doble de rápido.
    /// 4 = cuatro veces más rápido.
    public float cadenceMultiplier = 3f;

    /// Tiempo de espera entre ráfagas.
    public float cooldown = 2f;

    private enum State
    {
        Burst,
        Cooldown
    }

    [SerializeField]
    private State state = State.Cooldown;

    private float stateEndTime;
    private float nextShotTime;

    public override void Tick(bool canFire)
    {
        switch (state)
        {
            case State.Burst:

                // ¿Ha terminado la ráfaga?
                if (Time.time >= stateEndTime)
                {
                    state = State.Cooldown;
                    stateEndTime = Time.time + cooldown;
                    return;
                }

                if (!canFire)
                    return;

                // ¿Toca disparar?
                if (Time.time >= nextShotTime)
                {
                    if (weapon.Fire())
                    {
                        float shotDelay = weapon.ShotInterval / cadenceMultiplier;
                        nextShotTime = Time.time + shotDelay;
                    }
                }

                break;

            case State.Cooldown:

                // Todavía enfriándose
                if (Time.time < stateEndTime)
                    return;

                // Ya terminó el cooldown, pero no hay objetivo.
                if (!canFire)
                    return;

                // Hay objetivo: comienza una nueva ráfaga.
                state = State.Burst;
                stateEndTime = Time.time + burstDuration;
                nextShotTime = Time.time;

                break;
        }
    }
}