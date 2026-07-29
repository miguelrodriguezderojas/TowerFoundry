using System.Collections.Generic;
using UnityEngine;

public class TurretCombat : MonoBehaviour
{
    private TurretTargetFinder targetFinder;

    public TurretTargetFinder TargetFinder => targetFinder;

    private TurretAimer turretAimer;

    public TurretAimer TurretAimer => turretAimer;

    private WeaponBuiltModule weaponBuiltModule;

    public WeaponBuiltModule WeaponBuiltModule => weaponBuiltModule;

    public bool combatActive = false;

    [SerializeField]
    private Turret turret;

    private void Awake()
    {
        targetFinder = new TurretTargetFinder(TargetFinderMode.ClosestEnemy, transform);
        turretAimer = new TurretAimer();
    }

    private void Update()
    {
        if (!combatActive)
            return;

        Enemy target = targetFinder.AcquireNewTarget(turret.stats.Range);

        if (target == null)
            return;

        turretAimer.AimTo(target.aimOrigin.position, 50f);

        weaponBuiltModule.TryShoot(target);
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretAimer.SetRotators(rotators);
    }

    public void SetMuzzleOrigin(Transform muzzleOrigin)
    {
        turretAimer.SetMuzzleOrigin(muzzleOrigin);
    }

    public void SetWeaponBuiltModule(WeaponBuiltModule weaponBuiltModule)
    {
        this.weaponBuiltModule = weaponBuiltModule;
    }

    private void OnDrawGizmos()
    {
        if (turret == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, turret.stats.Range);
    }
}
