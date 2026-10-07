using UnityEngine;

public class BurstFireBattery : MonoBehaviour
{
    //public float burstDuration = 1.5f;

    //public float cadenceMultiplier = 3f;

    //public float cooldown = 2f;

    //private enum State
    //{
    //    Burst,
    //    Cooldown,
    //    WaitingLastInterval
    //}

    //private State state = State.Cooldown;

    //private int shotsRemaining;

    //private float nextShotTime;
    //private float stateEndTime;

    //public void Initialize(WeaponBuiltModule weapon)
    //{
    //    //base.Initialize(weapon);
    //    state = State.Cooldown;
    //    shotsRemaining = 0;
    //    nextShotTime = stateEndTime = 0f;
    //}

    //public void Tick(bool targetAcquired, float precision, float maxDeviationAngle)
    //{
    //    switch (state)
    //    {
    //        case State.Burst:

    //            if (!targetAcquired)
    //            {
    //                weapon.SetAttackingTarget(false);
    //                return;
    //            }

    //            weapon.SetAttackingTarget(true);

    //            if (Time.time < nextShotTime)
    //                return;

    //            if (!weapon.Fire(precision, maxDeviationAngle))
    //                return;

    //            shotsRemaining--;

    //            nextShotTime = Time.time + weapon.CurrentShotInterval;

    //            if (shotsRemaining == 0)
    //            {
    //                state = State.WaitingLastInterval;
    //            }

    //            break;

    //        case State.WaitingLastInterval:

    //            // Esperamos un intervalo completo después
    //            // de la última orden enviada.
    //            if (Time.time < nextShotTime)
    //                return;

    //            StartCooldown();

    //            break;

    //        case State.Cooldown:

    //            if (Time.time < stateEndTime)
    //                return;

    //            if (!targetAcquired)
    //            {
    //                return;
    //            }

    //            StartBurst();

    //            break;
    //    }
    //}

    //private void StartBurst()
    //{
    //    weapon.SetCadenceMultiplier(cadenceMultiplier);

    //    shotsRemaining = Mathf.Max(1, Mathf.RoundToInt(burstDuration / weapon.CurrentShotInterval));

    //    nextShotTime = Time.time;

    //    state = State.Burst;
    //}

    //private void StartCooldown()
    //{
    //    weapon.SetAttackingTarget(false);

    //    weapon.SetCadenceMultiplier(1f);

    //    state = State.Cooldown;
    //    stateEndTime = Time.time + cooldown;
    //}
}