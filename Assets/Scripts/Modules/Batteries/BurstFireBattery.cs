using UnityEngine;

public class BurstFireBattery : FireBattery
{
    public float burstDuration = 1.5f;

    public float cadenceMultiplier = 3f;

    public float cooldown = 2f;

    private enum State
    {
        Burst,
        Cooldown,
        WaitingLastInterval
    }

    private State state = State.Cooldown;

    private int shotsRemaining;

    private float nextShotTime;
    private float stateEndTime;

    public override void Tick(bool canFire)
    {
        switch (state)
        {
            case State.Burst:

                if (!canFire)
                    return;

                if (weapon.IsBusy)
                    return;

                if (Time.time < nextShotTime)
                    return;

                if (!weapon.Fire())
                    return;

                shotsRemaining--;

                nextShotTime = Time.time + weapon.CurrentShotInterval;

                Debug.Log($"Shot Fired | Time: {Time.time} | Next Shot: {nextShotTime} | Remaining Shots: {shotsRemaining}");

                if (shotsRemaining == 0)
                {
                    state = State.WaitingLastInterval;
                }

                break;

            case State.WaitingLastInterval:

                // Esperamos un intervalo completo después
                // de la última orden enviada.
                if (Time.time < nextShotTime)
                    return;

                StartCooldown();

                break;

            case State.Cooldown:

                if (Time.time < stateEndTime)
                    return;

                if (!canFire)
                    return;

                StartBurst();

                break;
        }
    }

    private void StartBurst()
    {
        weapon.SetCadenceMultiplier(cadenceMultiplier);

        shotsRemaining = Mathf.Max(1, Mathf.RoundToInt(burstDuration / weapon.CurrentShotInterval));

        nextShotTime = Time.time;

        state = State.Burst;

        Debug.Log($"Start Burst | Time: {Time.time} | Next Shot: {nextShotTime}");
    }

    private void StartCooldown()
    {
        weapon.SetCadenceMultiplier(1f);

        state = State.Cooldown;
        stateEndTime = Time.time + cooldown;

        Debug.Log($"Start Cooldown | Time: {Time.time} | End Time: {stateEndTime}");
    }
}